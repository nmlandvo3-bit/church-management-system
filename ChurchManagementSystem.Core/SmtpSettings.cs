using System;
using System.IO;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace ChurchManagementSystem.Core
{
    /// <summary>
    /// The email account of the church. It is entered in the program and kept in one file for the current Windows account.
    /// Windows encrypts the file, so it cannot be read by another account or on another computer.
    /// </summary>
    public sealed class SmtpSettings
    {
        public const string GmailHost = "smtp.gmail.com";
        public const int UsualPort = 587;
        private static readonly byte[] Purpose = Encoding.UTF8.GetBytes("ChurchManagementStandalone email 1");

        public static string SettingsFile { get; set; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ChurchManagementStandalone", "email.dat");

        public string Host { get; private set; }
        public int Port { get; private set; }
        public string From { get; private set; }
        public string Password { get; private set; }

        public bool IsComplete => !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(From)
                                  && !string.IsNullOrEmpty(Password);

        /// <summary>Reads the saved settings. They are incomplete when email is not set up, or when the file cannot be read here.</summary>
        public static SmtpSettings Load()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    byte[] plain = ProtectedData.Unprotect(File.ReadAllBytes(SettingsFile), Purpose, DataProtectionScope.CurrentUser);
                    string[] parts = Encoding.UTF8.GetString(plain).Split('\n');
                    if (parts.Length == 4) return Create(parts[0], parts[1], parts[2], parts[3]);
                }
            }
            catch (Exception ex) when (ex is CryptographicException || ex is IOException || ex is UnauthorizedAccessException)
            {
                Logger.Log(ex, "Reading the email settings");
            }

            return Create(GmailHost, null, "", "");
        }

        public static SmtpSettings Create(string host, string port, string from, string password)
        {
            return new SmtpSettings
            {
                Host = host,
                Port = int.TryParse(port, out int number) ? number : UsualPort,
                From = from,
                Password = password
            };
        }

        /// <summary>
        /// Checks what the person typed. An empty password keeps the saved one, but only for the same account and server,
        /// so that a saved password is never sent anywhere else.
        /// </summary>
        public static SmtpSettings Check(SmtpSettings saved, string from, string password, string host, string port)
        {
            from = Address(from).Address;
            host = (host ?? "").Trim();
            if (Uri.CheckHostName(host) == UriHostNameType.Unknown) throw new UserMessageException("Please type the mail server, for example " + GmailHost + ".");
            if (!int.TryParse((port ?? "").Trim(), out int number) || number < 1 || number > 65535)
                throw new UserMessageException("Please type the port as a number. It is usually " + UsualPort + ".");
            if (number == 465) throw new UserMessageException("This program cannot use port 465. Please use port " + UsualPort + ".");

            password = (password ?? "").Trim();
            // Google shows app passwords in groups of four letters with spaces between them.
            if (host.Equals(GmailHost, StringComparison.OrdinalIgnoreCase)) password = password.Replace(" ", "");
            if (password.IndexOfAny(new[] { '\r', '\n' }) >= 0) throw new UserMessageException("The password must be one line.");
            if (password.Length == 0)
            {
                bool same = saved != null && saved.IsComplete && saved.Port == number && host.Equals(saved.Host, StringComparison.OrdinalIgnoreCase)
                            && from.Equals(saved.From, StringComparison.OrdinalIgnoreCase);
                if (!same) throw new UserMessageException("Please type the password for this email address.");
                password = saved.Password;
            }

            return new SmtpSettings { Host = host, Port = number, From = from, Password = password };
        }

        /// <summary>Reads one plain email address, or explains what is wrong.</summary>
        public static MailAddress Address(string text)
        {
            text = (text ?? "").Trim();
            try
            {
                var address = new MailAddress(text);
                if (address.Address == text && address.Host.Contains(".")) return address;
            }
            catch (ArgumentException)
            {
            }
            catch (FormatException)
            {
            }

            throw new UserMessageException("Please type one complete email address, for example name@example.org.");
        }

        internal void Save()
        {
            byte[] plain = Encoding.UTF8.GetBytes(string.Join("\n", Host, Port.ToString(System.Globalization.CultureInfo.InvariantCulture), From, Password));
            byte[] data = ProtectedData.Protect(plain, Purpose, DataProtectionScope.CurrentUser);
            Array.Clear(plain, 0, plain.Length);
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile));
            // Written next to the old file first, so that a failure does not damage the settings that work.
            string next = SettingsFile + ".new";
            File.WriteAllBytes(next, data);
            if (File.Exists(SettingsFile)) File.Replace(next, SettingsFile, null);
            else File.Move(next, SettingsFile);
        }
    }

    /// <summary>Saves or removes the email account. Only a person who may manage users can do this, and the audit log records it.</summary>
    public sealed class EmailSettingsStore
    {
        private readonly string connectionString;

        public EmailSettingsStore(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void Save(SmtpSettings settings)
        {
            RequireAccess();
            settings.Save();
            new UserStore(connectionString).Audit("Email settings saved", "Address: " + settings.From + ", server: " + settings.Host + ", computer: " + Environment.MachineName);
        }

        public void Remove()
        {
            RequireAccess();
            File.Delete(SmtpSettings.SettingsFile);
            new UserStore(connectionString).Audit("Email settings removed", "Computer: " + Environment.MachineName);
        }

        public void RequireAccess()
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(connectionString))
            using (var command = Db.Command(connection, "EXEC dbo.CheckAccess 'Users', 2"))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
