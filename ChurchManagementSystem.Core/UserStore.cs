using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;

namespace ChurchManagementSystem.Core
{
    /// <summary>Signs people in and manages their accounts. The database checks the caller's role on every change.</summary>
    public sealed class UserStore
    {
        public const int MinimumPasswordLength = 10;
        public const int AttemptsBeforeLock = 5;
        public const int LockMinutes = 15;
        private const string WrongSignIn = "The user name or password is not correct.";
        private const string WrongCode = "The user name or recovery code is not correct.";
        private const string CodeLetters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        private static readonly string UnknownUserHash = PasswordHasher.Hash(Guid.NewGuid().ToString());

        private readonly string connectionString;

        public UserStore(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public SignedInUser SignIn(string username, string password)
        {
            username = (username ?? "").Trim();
            Check(username, password, "PasswordHash", WrongSignIn);
            Execute("UPDATE dbo.Users SET LastSignIn = SYSDATETIME() WHERE Username = @p0", username);

            var user = new SignedInUser();
            DataRow row = Table("SELECT Username, Role, MustChangePassword, RecoveryHash FROM dbo.Users WHERE Username = @p0", username).Rows[0];
            user.Username = (string)row[0];
            user.Role = (string)row[1];
            user.MustChangePassword = (bool)row[2];
            user.HasRecoveryCode = row[3] != DBNull.Value;
            foreach (DataRow level in Table("SELECT Area, Level FROM dbo.RolePermissions WHERE Role = @p0", user.Role).Rows)
            {
                if (Enum.TryParse((string)level[0], out Area area)) user.Levels[area] = (AccessLevel)(byte)level[1];
            }

            Audit("Signed in", "User: " + user.Username);
            return user;
        }

        /// <summary>Asks the signed-in person to prove who they are, for example before deleting everything.</summary>
        public void ConfirmPassword(string username, string password)
        {
            Check(username, password, "PasswordHash", "The password is not correct.");
        }

        public void ChangePassword(string username, string oldPassword, string newPassword)
        {
            ConfirmPassword(username, oldPassword);
            if (oldPassword == newPassword) throw new UserMessageException("The new password must be different from the old one.");
            SetPassword(username, newPassword, false);
        }

        /// <summary>Replaces the person's recovery code and returns the new one. It cannot be shown again.</summary>
        public string NewRecoveryCode(string username)
        {
            string code = RandomCode(4);
            Execute("UPDATE dbo.Users SET RecoveryHash = @p1 WHERE Username = @p0", username, PasswordHasher.Hash(Normalise(code)));
            return code;
        }

        public void CheckRecoveryCode(string username, string code)
        {
            Check((username ?? "").Trim(), Normalise(code), "RecoveryHash", WrongCode);
        }

        /// <summary>Sets a new password with a recovery code. Each code works once.</summary>
        public void Recover(string username, string code, string newPassword)
        {
            username = (username ?? "").Trim();
            CheckRecoveryCode(username, code);
            RequireStrong(username, newPassword);
            Execute("UPDATE dbo.Users SET PasswordHash = @p1, RecoveryHash = NULL, MustChangePassword = 0 WHERE Username = @p0",
                username, PasswordHasher.Hash(newPassword));
            Audit("Password recovered", "User: " + username);
        }

        public void Rename(string username, string password, string newUsername)
        {
            ConfirmPassword(username, password);
            newUsername = RequireUsername(newUsername);
            RequireFree(newUsername, username);
            Execute("UPDATE dbo.Users SET Username = @p1 WHERE Username = @p0", username, newUsername);
        }

        public DataTable List()
        {
            return Table("SELECT Username AS [User name], Role, IsActive AS [Can sign in], LastSignIn AS [Last sign-in] FROM dbo.Users ORDER BY Username");
        }

        public string[] Roles()
        {
            return Table("SELECT Name FROM dbo.Roles ORDER BY Name").Rows.Cast<DataRow>().Select(r => (string)r[0]).ToArray();
        }

        /// <summary>Adds a person and returns their temporary password.</summary>
        public string Add(string username, string role)
        {
            username = RequireUsername(username);
            RequireFree(username, null);
            string password = RandomCode(3);
            Execute("INSERT INTO dbo.Users (Username, PasswordHash, Role) VALUES (@p0, @p1, @p2)", username, PasswordHasher.Hash(password), role);
            return password;
        }

        public void SetRole(string username, string role)
        {
            Execute("UPDATE dbo.Users SET Role = @p1 WHERE Username = @p0", username, role);
        }

        public void SetActive(string username, bool active)
        {
            Execute("UPDATE dbo.Users SET IsActive = @p1 WHERE Username = @p0", username, active ? 1 : 0);
        }

        /// <summary>Gives a person a new temporary password and returns it. Any lock is lifted and the old recovery code stops working.</summary>
        public string ResetPassword(string username)
        {
            string password = RandomCode(3);
            Execute("UPDATE dbo.Users SET PasswordHash = @p1, RecoveryHash = NULL, MustChangePassword = 1, FailedAttempts = 0, LockedUntilUtc = NULL WHERE Username = @p0",
                username, PasswordHasher.Hash(password));
            return password;
        }

        public void Audit(string action, string details)
        {
            Execute("EXEC dbo.WriteAudit @p0, @p1", action, details);
        }

        private void SetPassword(string username, string password, bool mustChange)
        {
            RequireStrong(username, password);
            Execute("UPDATE dbo.Users SET PasswordHash = @p1, MustChangePassword = @p2 WHERE Username = @p0",
                username, PasswordHasher.Hash(password), mustChange ? 1 : 0);
        }

        /// <summary>Compares a password or recovery code, counts wrong attempts, and locks the account after too many.</summary>
        private void Check(string username, string secret, string column, string wrong)
        {
            DataTable found = Table("SELECT " + (column == "RecoveryHash" ? "RecoveryHash" : "PasswordHash") +
                ", IsActive, DATEDIFF(second, SYSUTCDATETIME(), LockedUntilUtc) FROM dbo.Users WHERE Username = @p0", username);
            if (found.Rows.Count == 0)
            {
                // The same amount of work, so the time taken does not reveal which user names exist.
                PasswordHasher.Verify(secret, UnknownUserHash);
                Audit("Sign-in refused", "Unknown user name");
                throw new UserMessageException(wrong);
            }

            DataRow row = found.Rows[0];
            if (row[2] != DBNull.Value && (int)row[2] > 0)
            {
                throw new UserMessageException("There were too many wrong attempts. Please try again in " + ((int)row[2] / 60 + 1) + " minutes.");
            }

            bool correct = PasswordHasher.Verify(secret, row[0] == DBNull.Value ? UnknownUserHash : (string)row[0]);
            if (correct && (bool)row[1])
            {
                Execute("UPDATE dbo.Users SET FailedAttempts = 0, LockedUntilUtc = NULL WHERE Username = @p0", username);
                return;
            }

            Execute("UPDATE dbo.Users SET FailedAttempts = CASE WHEN FailedAttempts + 1 >= @p1 THEN 0 ELSE FailedAttempts + 1 END, " +
                "LockedUntilUtc = CASE WHEN FailedAttempts + 1 >= @p1 THEN DATEADD(minute, @p2, SYSUTCDATETIME()) END WHERE Username = @p0",
                username, AttemptsBeforeLock, LockMinutes);
            Audit("Sign-in refused", "User: " + username + (correct ? " (account is switched off)" : ""));
            throw new UserMessageException(wrong);
        }

        internal static void RequireStrong(string username, string password)
        {
            if ((password ?? "").Trim().Length < MinimumPasswordLength)
                throw new UserMessageException("Please choose a password of at least " + MinimumPasswordLength + " characters. A few unrelated words work well.");
            if (password.IndexOf(username, StringComparison.OrdinalIgnoreCase) >= 0)
                throw new UserMessageException("The password must not contain the user name.");
            if (password.Distinct().Count() < 5)
                throw new UserMessageException("Please choose a password with more different characters.");
        }

        internal static string RequireUsername(string username)
        {
            username = (username ?? "").Trim();
            if (username.Length < 3 || username.Length > 50 || !username.All(c => char.IsLetterOrDigit(c) || " ._-@".IndexOf(c) >= 0))
                throw new UserMessageException("A user name needs 3 to 50 letters or numbers. Spaces and . _ - @ are also allowed.");
            return username;
        }

        private void RequireFree(string username, string except)
        {
            if (Table("SELECT 1 FROM dbo.Users WHERE Username = @p0 AND Username <> @p1", username, except ?? "").Rows.Count > 0)
                throw new UserMessageException("That user name is already in use.");
        }

        private static string RandomCode(int groups)
        {
            byte[] bytes = new byte[groups * 5];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(bytes);
            string letters = new string(bytes.Select(b => CodeLetters[b % CodeLetters.Length]).ToArray());
            return string.Join("-", Enumerable.Range(0, groups).Select(i => letters.Substring(i * 5, 5)));
        }

        private static string Normalise(string code)
        {
            return new string((code ?? "").ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
        }

        private DataTable Table(string sql, params object[] values)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var adapter = Db.Adapter(connection, sql, values))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        private void Execute(string sql, params object[] values)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = Db.Command(connection, sql, values))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
