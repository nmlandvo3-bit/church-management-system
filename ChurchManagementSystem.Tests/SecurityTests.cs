using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class SecurityTests
    {
        private const string Admin = "System Administrator";
        private const string Good = "Quiet river stone 7";

        // Members, Ministries, Finance, Assets, Staff, PreschoolRecords, PreschoolClasses, Users, Audit, Backup
        [DataTestMethod]
        [DataRow("System Administrator", "3333333333")]
        [DataRow("Church Administrator", "3313301010")]
        [DataRow("Church Secretary", "2201100000")]
        [DataRow("Finance Officer", "0020000000")]
        [DataRow("Asset Manager", "0003000000")]
        [DataRow("Preschool Administrator", "0000033000")]
        [DataRow("Teacher", "0000002000")]
        [DataRow("Read-only User", "1101100000")]
        public void Database_allows_each_role_exactly_its_changes(string role, string levels)
        {
            var problems = new List<string>();
            DataTable tables = Table("SELECT TableName, Area FROM dbo.TableAreas WHERE Area <> 'System' AND OBJECT_ID('dbo.' + QUOTENAME(TableName)) IS NOT NULL");
            Assert.IsTrue(tables.Rows.Count > 30, "Only " + tables.Rows.Count + " tables are protected.");
            foreach (DataRow row in tables.Rows)
            {
                int level = levels[(int)Enum.Parse(typeof(Area), (string)row["Area"])] - '0';
                string table = (string)row["TableName"];
                if (Changes(role, table, false) != (level >= 2)) problems.Add(table + " update");
                if (Changes(role, table, true) != (level >= 3)) problems.Add(table + " delete");
            }

            Assert.AreEqual(0, problems.Count, role + ": " + string.Join(", ", problems));
        }

        /// <summary>Tries a change on one filled-in row and rolls it back. True if the database allowed it.</summary>
        private static bool Changes(string role, string table, bool delete)
        {
            DataTable columns = Table("SELECT c.name, t.name AS type, c.max_length FROM sys.columns c JOIN sys.types t ON t.user_type_id = c.user_type_id " +
                "WHERE c.object_id = OBJECT_ID('dbo.' + QUOTENAME(@p0)) AND c.is_identity = 0 AND c.generated_always_type = 0 AND c.is_computed = 0 ORDER BY c.column_id", table);
            string names = string.Join(", ", columns.Rows.Cast<DataRow>().Select(c => "[" + c["name"] + "]"));
            string values = string.Join(", ", columns.Rows.Cast<DataRow>().Select(Value));
            DataTable keys = Table("SELECT OBJECT_NAME(parent_object_id) AS child, name FROM sys.foreign_keys WHERE OBJECT_ID('dbo.' + QUOTENAME(@p0)) IN (parent_object_id, referenced_object_id)", table);
            using (var person = new SqlConnection(TestDatabase.As(role)))
            {
                person.Open();
                using (var transaction = person.BeginTransaction())
                {
                    // The row is added with the trigger off, so that the test does not depend on the right to add.
                    Run(person, transaction, "DISABLE TRIGGER ALL ON dbo.[" + table + "]");
                    foreach (DataRow key in keys.Rows)
                        Run(person, transaction, "ALTER TABLE dbo.[" + key["child"] + "] NOCHECK CONSTRAINT [" + key["name"] + "]");
                    Run(person, transaction, "ALTER TABLE dbo.[" + table + "] NOCHECK CONSTRAINT ALL");
                    Run(person, transaction, "IF NOT EXISTS (SELECT 1 FROM dbo.[" + table + "]) INSERT INTO dbo.[" + table + "] (" + names + ") VALUES (" + values + ")");
                    // Only the trigger that checks the role. The rules of the books have tests of their own.
                    Run(person, transaction, "ENABLE TRIGGER [TR_Audit_" + table + "] ON dbo.[" + table + "]");
                    string first = "[" + columns.Rows[0]["name"] + "]";
                    try
                    {
                        Run(person, transaction, delete
                            ? "DELETE FROM dbo.[" + table + "]"
                            : "UPDATE dbo.[" + table + "] SET " + first + " = " + first);
                        return true;
                    }
                    catch (SqlException ex) when (ex.Errors[0].Number == 50100)
                    {
                        return false;
                    }
                }
            }
        }

        private static string Value(DataRow column)
        {
            string type = (string)column["type"];
            if (type.Contains("char") || type.Contains("text")) return "'1'";
            if (type.Contains("date")) return "'2020-01-01'";
            if (type == "image" || type.Contains("binary")) return "0x01";
            return "1";
        }

        [TestMethod]
        public void Every_table_has_an_area_so_none_is_left_unprotected()
        {
            Assert.AreEqual(0, TestDatabase.Scalar("SELECT COUNT(*) FROM sys.tables t WHERE t.temporal_type <> 1 AND t.name NOT IN ('Users', 'AuditLog', 'SchemaVersions') " +
                "AND NOT EXISTS (SELECT 1 FROM sys.triggers g WHERE g.parent_id = t.object_id AND g.name = 'TR_Audit_' + t.name AND g.is_disabled = 0)"));
        }

        [TestMethod]
        public void Not_signed_in_or_switched_off_people_cannot_change_records()
        {
            Assert.IsFalse(Changes(null, "NewMembers", false));
            TestDatabase.Users.Add("Leaver", Admin);
            Assert.IsTrue(Changes("Leaver", "NewMembers", false));
            TestDatabase.Users.SetActive("Leaver", false);
            Assert.IsFalse(Changes("Leaver", "NewMembers", false));
        }

        [TestMethod]
        public void Audit_log_records_who_changed_what_without_private_values()
        {
            string name = "Audit " + Guid.NewGuid().ToString("N");
            Execute(Admin, "INSERT INTO dbo.NewAdmissions (Fullname, Picture, Gender, Date_of_Birth, Medical, Nationality, Date_of_Admission, Physical_Address) " +
                "VALUES (@p0, 0x01, 'Female', '2020-01-01', 'SecretIllness', 'x', 'x', 'x')", name);
            Execute(Admin, "UPDATE dbo.NewAdmissions SET Medical = 'OtherIllness' WHERE Fullname = @p0", name);
            Execute(Admin, "DELETE FROM dbo.NewAdmissions WHERE Fullname = @p0", name);

            DataTable log = AuditStore.Find(TestDatabase.As(Admin), DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), name);
            CollectionAssert.AreEqual(new[] { "Deleted", "Changed", "Added" }, log.Rows.Cast<DataRow>().Select(r => (string)r["What"]).ToArray());
            Assert.IsTrue(log.Rows.Cast<DataRow>().All(r => (string)r["Who"] == Admin));
            Assert.AreEqual("Private value changed: Medical", log.Rows[1]["Details"]);
            Assert.AreEqual(0, TestDatabase.Scalar("SELECT COUNT(*) FROM dbo.AuditLog WHERE CONCAT(Details, OldValues, NewValues) LIKE '%Illness%'"));

            // The Church Administrator may read the log, but not entries about children.
            Assert.AreEqual(0, AuditStore.Find(TestDatabase.As("Church Administrator"), DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), name).Rows.Count);
            Assert.AreEqual(0, AuditStore.Find(TestDatabase.As("Teacher"), DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), "").Rows.Count);
        }

        [TestMethod]
        public void Audit_log_cannot_be_changed_or_deleted()
        {
            Assert.ThrowsException<SqlException>(() => Execute(Admin, "DELETE FROM dbo.AuditLog"));
            Assert.ThrowsException<SqlException>(() => Execute(Admin, "UPDATE dbo.AuditLog SET Username = 'x'"));
        }

        [TestMethod]
        public void New_person_signs_in_chooses_a_password_and_gets_only_their_role()
        {
            string temporary = TestDatabase.Users.Add("Nomsa", "Finance Officer");
            var store = new UserStore(TestDatabase.As(null));
            SignedInUser user = store.SignIn("nomsa", temporary);
            Assert.IsTrue(user.MustChangePassword);
            Assert.AreEqual(AccessLevel.Change, user.Levels[Area.Finance]);
            Assert.AreEqual(AccessLevel.None, user.Levels[Area.PreschoolRecords]);

            var own = new UserStore(TestDatabase.As("Nomsa"));
            foreach (string weak in new[] { "short", "aaaaaaaaaaaa", "my nomsa password", temporary })
                Assert.ThrowsException<UserMessageException>(() => own.ChangePassword("Nomsa", temporary, weak), weak);
            own.ChangePassword("Nomsa", temporary, Good);
            Assert.IsFalse(store.SignIn("Nomsa", Good).MustChangePassword);
            Assert.ThrowsException<UserMessageException>(() => store.SignIn("Nomsa", Good.ToUpperInvariant()));
            Assert.ThrowsException<UserMessageException>(() => store.SignIn("Nomsa", temporary));
        }

        [TestMethod]
        public void Too_many_wrong_passwords_lock_the_account_and_a_reset_unlocks_it()
        {
            TestDatabase.Users.Add("Locked", "Teacher");
            var store = new UserStore(TestDatabase.As(null));
            for (int i = 0; i < UserStore.AttemptsBeforeLock; i++) Assert.ThrowsException<UserMessageException>(() => store.SignIn("Locked", "wrong"));
            StringAssert.Contains(Assert.ThrowsException<UserMessageException>(() => store.SignIn("Locked", "wrong")).Message, "too many");
            string temporary = new UserStore(TestDatabase.As(Admin)).ResetPassword("Locked");
            Assert.AreEqual("Locked", store.SignIn("Locked", temporary).Username);
        }

        [TestMethod]
        public void Recovery_code_works_once()
        {
            TestDatabase.Users.Add("Forgetful", Admin);
            string code = new UserStore(TestDatabase.As("Forgetful")).NewRecoveryCode("Forgetful");
            var store = new UserStore(TestDatabase.As(null));
            Assert.ThrowsException<UserMessageException>(() => store.Recover("Forgetful", "AAAAA-AAAAA-AAAAA-AAAAA", Good));
            store.Recover("Forgetful", code.ToLowerInvariant().Replace("-", " "), Good);
            Assert.AreEqual("Forgetful", store.SignIn("Forgetful", Good).Username);
            Assert.ThrowsException<UserMessageException>(() => store.Recover("Forgetful", code, Good + "x"));
            Assert.ThrowsException<UserMessageException>(() => store.CheckRecoveryCode("Teacher", ""));
        }

        [TestMethod]
        public void Only_administrators_manage_other_accounts()
        {
            foreach (string role in new[] { "Church Administrator", "Finance Officer", "Teacher" })
            {
                var store = new UserStore(TestDatabase.As(role));
                Refused(() => store.SetRole(role, Admin));
                Refused(() => store.Add("Sneaky " + role, Admin));
                Refused(() => store.ResetPassword(Admin));
                Refused(() => store.NewRecoveryCode(Admin));
                Refused(() => store.SetActive(Admin, false));
            }

            Refused(() => new UserStore(TestDatabase.As(null)).SetRole("Teacher", Admin));
        }

        [TestMethod]
        public void Nobody_can_change_what_the_roles_mean_from_the_program()
        {
            foreach (string role in new[] { Admin, "Teacher" })
            {
                Refused(() => Execute(role, "UPDATE dbo.RolePermissions SET Level = 3"));
                Refused(() => Execute(role, "DELETE FROM dbo.TableAreas"));
                Refused(() => Execute(role, "INSERT INTO dbo.Roles VALUES ('Owner')"));
            }

            Refused(() => Execute("Ghost", "INSERT INTO dbo.Users (Username, PasswordHash, Role) VALUES ('Ghost', 'x', 'System Administrator')"));
        }

        [TestMethod]
        public void People_can_rename_only_themselves()
        {
            string password = TestDatabase.Users.Add("Old name", "Teacher");
            var own = new UserStore(TestDatabase.As("Old name"));
            Assert.ThrowsException<UserMessageException>(() => own.Rename("Old name", password, "Teacher"));
            own.Rename("Old name", password, "New name");
            Assert.AreEqual("New name", new UserStore(TestDatabase.As(null)).SignIn("New name", password).Username);
            Refused(() => Execute("Teacher", "UPDATE dbo.Users SET Username = 'Stolen' WHERE Username = 'New name'"));
        }

        [TestMethod]
        public void The_last_administrator_cannot_be_removed()
        {
            using (var connection = new SqlConnection(TestDatabase.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    var ex = Assert.ThrowsException<SqlException>(() => Run(connection, transaction, "UPDATE dbo.Users SET IsActive = 0 WHERE Role = 'System Administrator'"));
                    Assert.AreEqual(50102, ex.Errors[0].Number);
                }
            }
        }

        [TestMethod]
        public void Existing_passwords_keep_working_in_any_case_and_new_ones_are_exact()
        {
            string old = PasswordHasher.HashExisting("Church1 ");
            Assert.IsTrue(PasswordHasher.Verify("church1", old));
            Assert.IsFalse(PasswordHasher.Verify("church2", old));
            string hash = PasswordHasher.Hash("Church1");
            Assert.IsTrue(PasswordHasher.Verify("Church1", hash));
            Assert.IsFalse(PasswordHasher.Verify("church1", hash));
            Assert.AreNotEqual(hash, PasswordHasher.Hash("Church1"));
            Assert.IsFalse(PasswordHasher.Verify("Church1", "Church1"));
        }

        [TestMethod]
        public void Every_screen_has_an_access_rule()
        {
            string root = Path.Combine(Path.GetDirectoryName(Here()), "..", "Church Management System");
            string rules = File.ReadAllText(Path.Combine(root, "Security", "Screens.cs"));
            var missing = new List<string>();
            int count = 0;
            foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories).Where(f => !f.EndsWith(".Designer.cs") && !Regex.IsMatch(f, @"[\\/](bin|obj)[\\/]")))
            {
                string code = File.ReadAllText(file);
                Assert.IsFalse(Regex.IsMatch(code, @"class (?!Form1|ChurchForm)\w+\s*:\s*Form\b"), file + " does not use ChurchForm.");
                Match form = Regex.Match(code, @"class (\w+)\s*:\s*ChurchForm\b");
                if (!form.Success) continue;
                count++;
                string name = (Regex.Match(code, @"namespace ([\w.]+)").Groups[1].Value + "." + form.Groups[1].Value).Substring("Church_Management_System.".Length);
                if (!rules.Contains("\"" + name + "\"")) missing.Add(name);
            }

            Assert.IsTrue(count > 30, "Only " + count + " screens were found.");
            Assert.AreEqual(0, missing.Count, string.Join(", ", missing));
        }

        private static string Here([CallerFilePath] string path = "") => path;

        private static void Refused(Action action)
        {
            Assert.AreEqual(50100, Assert.ThrowsException<SqlException>(action).Errors[0].Number);
        }

        private static void Execute(string username, string sql, params object[] values)
        {
            using (var connection = new SqlConnection(TestDatabase.As(username)))
            using (var command = Db.Command(connection, sql, values))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static void Run(SqlConnection connection, SqlTransaction transaction, string sql)
        {
            using (var command = new SqlCommand(sql, connection, transaction)) command.ExecuteNonQuery();
        }

        private static DataTable Table(string sql, params object[] values)
        {
            using (var connection = new SqlConnection(TestDatabase.ConnectionString))
            using (var adapter = Db.Adapter(connection, sql, values))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
