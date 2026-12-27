using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class EmailSettingsTests
    {
        private const string Secret = "made-up secret";
        private string normalFile;

        [TestInitialize]
        public void UseATestFile()
        {
            normalFile = SmtpSettings.SettingsFile;
            SmtpSettings.SettingsFile = Path.Combine(Path.GetTempPath(), "church-email-" + Guid.NewGuid().ToString("N"), "email.dat");
        }

        [TestCleanup]
        public void RemoveTheTestFile()
        {
            string folder = Path.GetDirectoryName(SmtpSettings.SettingsFile);
            SmtpSettings.SettingsFile = normalFile;
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }

        private static SmtpSettings Typed(string from = "church@example.test", string password = Secret, string host = "mail.example.test", string port = "587", SmtpSettings saved = null)
        {
            return SmtpSettings.Check(saved, from, password, host, port);
        }

        [TestMethod]
        public void Settings_are_saved_encrypted_and_can_be_removed()
        {
            var store = new EmailSettingsStore(TestDatabase.As("System Administrator"));
            Assert.IsFalse(SmtpSettings.Load().IsComplete);
            Assert.AreEqual(SmtpSettings.GmailHost, SmtpSettings.Load().Host);
            store.Save(Typed());
            store.Save(Typed(port: "2525"));
            SmtpSettings read = SmtpSettings.Load();
            Assert.AreEqual("church@example.test|mail.example.test|2525|" + Secret, read.From + "|" + read.Host + "|" + read.Port + "|" + read.Password);
            string file = Encoding.UTF8.GetString(File.ReadAllBytes(SmtpSettings.SettingsFile));
            Assert.IsFalse(file.Contains(Secret) || file.Contains("example"));
            Assert.AreEqual(1, Directory.GetFiles(Path.GetDirectoryName(SmtpSettings.SettingsFile)).Length);
            Assert.AreEqual(0, TestDatabase.Scalar("SELECT COUNT(*) FROM AuditLog WHERE CHARINDEX(@p0, CONCAT(Details, OldValues, NewValues)) > 0", Secret));
            Assert.IsTrue((int)TestDatabase.Scalar("SELECT COUNT(*) FROM AuditLog WHERE Action = 'Email settings saved' AND Details LIKE '%church@example.test%'") >= 2);
            store.Remove();
            store.Remove();
            Assert.IsFalse(SmtpSettings.Load().IsComplete);
        }

        [TestMethod]
        public void A_damaged_file_counts_as_not_set_up()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SmtpSettings.SettingsFile));
            File.WriteAllText(SmtpSettings.SettingsFile, "from another computer");
            Assert.IsFalse(SmtpSettings.Load().IsComplete);
        }

        [DataTestMethod]
        [DataRow("Church Administrator")]
        [DataRow("Church Secretary")]
        [DataRow("Finance Officer")]
        [DataRow("Asset Manager")]
        [DataRow("Preschool Administrator")]
        [DataRow("Teacher")]
        [DataRow("Read-only User")]
        public void Only_a_system_administrator_may_save_or_remove(string role)
        {
            var store = new EmailSettingsStore(TestDatabase.As(role));
            Assert.AreEqual(50100, Assert.ThrowsException<SqlException>(() => store.Save(Typed())).Number);
            Assert.AreEqual(50100, Assert.ThrowsException<SqlException>(() => store.Remove()).Number);
            Assert.IsFalse(File.Exists(SmtpSettings.SettingsFile));
        }

        [DataTestMethod]
        [DataRow("name", "x", "mail.example.test", "587", "email address")]
        [DataRow("a@example.test", "x", "", "587", "mail server")]
        [DataRow("a@example.test", "x", "mail server", "587", "mail server")]
        [DataRow("a@example.test", "x", "mail.example.test", "abc", "port")]
        [DataRow("a@example.test", "x", "mail.example.test", "465", "465")]
        [DataRow("a@example.test", " ", "mail.example.test", "587", "password")]
        public void Mistakes_are_explained(string from, string password, string host, string port, string words)
        {
            StringAssert.Contains(Assert.ThrowsException<UserMessageException>(() => Typed(from, password, host, port)).Message, words);
        }

        [TestMethod]
        public void A_saved_password_is_kept_only_for_the_same_account_and_server()
        {
            SmtpSettings saved = Typed();
            Assert.AreEqual(Secret, Typed(from: "CHURCH@example.test", password: "", saved: saved).Password);
            Assert.ThrowsException<UserMessageException>(() => Typed(from: "other@example.test", password: "", saved: saved));
            Assert.ThrowsException<UserMessageException>(() => Typed(host: "other.example.test", password: "", saved: saved));
            Assert.ThrowsException<UserMessageException>(() => Typed(port: "25", password: "", saved: saved));
        }

        [TestMethod]
        public void Spaces_in_a_google_app_password_are_ignored()
        {
            Assert.AreEqual("abcdefghijklmnop", Typed(host: "smtp.gmail.com", password: "abcd efgh ijkl mnop").Password);
            Assert.AreEqual(Secret, Typed().Password);
        }

        [TestMethod]
        public void An_email_reaches_a_server_over_a_secure_connection()
        {
            using (var server = new PretendServer(Secret))
            {
                SmtpSettings settings = Typed(host: "127.0.0.1", port: server.Port.ToString());
                using (MailMessage mail = EmailSender.Create(settings, "dan@example.test", "Hello", "First line\r\nSecond liné")) EmailSender.Send(settings, mail);
                string received = server.Received();
                StringAssert.Contains(received, "RCPT TO:<dan@example.test>");
                StringAssert.Contains(received, "Subject: Hello");
                string body = received.Substring(received.IndexOf("\n\n")).Replace("\nQUIT", "").Replace("\n", "");
                Assert.AreEqual("First line\r\nSecond liné", Encoding.UTF8.GetString(Convert.FromBase64String(body)));
            }
        }

        [TestMethod]
        public void A_wrong_password_gets_its_own_explanation()
        {
            using (var server = new PretendServer(Secret))
            {
                SmtpSettings settings = Typed(password: "wrong", host: "127.0.0.1", port: server.Port.ToString());
                using (MailMessage mail = EmailSender.Create(settings, "dan@example.test", "Hello", "Text"))
                    StringAssert.Contains(Assert.ThrowsException<UserMessageException>(() => EmailSender.Send(settings, mail)).Message, "did not accept the email address or password");
                Assert.IsFalse(server.Received().Contains("Subject:"));
            }
        }

        /// <summary>A mail server inside the test. It listens only on this computer and passes nothing on.</summary>
        private sealed class PretendServer : IDisposable
        {
            private readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
            private readonly X509Certificate2 certificate;
            private readonly RemoteCertificateValidationCallback before = ServicePointManager.ServerCertificateValidationCallback;
            private readonly List<string> lines = new List<string>();
            private readonly Task work;

            public PretendServer(string password)
            {
                using (RSA key = RSA.Create())
                {
                    var request = new CertificateRequest("CN=127.0.0.1", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    using (X509Certificate2 made = request.CreateSelfSigned(DateTimeOffset.Now.AddDays(-1), DateTimeOffset.Now.AddDays(1)))
                        certificate = new X509Certificate2(made.Export(X509ContentType.Pfx, "x"), "x");
                }

                string expected = certificate.GetCertHashString();
                ServicePointManager.ServerCertificateValidationCallback = (sender, shown, chain, errors) => shown != null && shown.GetCertHashString() == expected;
                listener.Start();
                Port = ((IPEndPoint)listener.LocalEndpoint).Port;
                work = Task.Run(() => Serve(password));
            }

            public int Port { get; }

            public string Received()
            {
                try
                {
                    work.Wait(5000);
                }
                catch (AggregateException)
                {
                    // The client may hang up early after a refusal.
                }

                lock (lines) return string.Join("\n", lines);
            }

            private void Serve(string password)
            {
                using (TcpClient client = listener.AcceptTcpClient())
                {
                    Stream stream = client.GetStream();
                    stream.ReadTimeout = 5000;
                    var reader = new StreamReader(stream, Encoding.ASCII);
                    void Say(string text)
                    {
                        byte[] bytes = Encoding.ASCII.GetBytes(text + "\r\n");
                        stream.Write(bytes, 0, bytes.Length);
                    }

                    Say("220 pretend");
                    bool secure = false, known = false;
                    for (string line = reader.ReadLine(); line != null; line = reader.ReadLine())
                    {
                        lock (lines) lines.Add(line);
                        string command = line.Split(' ')[0].ToUpperInvariant();
                        if (command == "EHLO") Say(secure ? "250-pretend\r\n250 AUTH LOGIN" : "250-pretend\r\n250 STARTTLS");
                        else if (command == "STARTTLS")
                        {
                            Say("220 go");
                            var safe = new SslStream(stream);
                            safe.AuthenticateAsServer(certificate, false, SslProtocols.Tls12, false);
                            stream = safe;
                            reader = new StreamReader(stream, Encoding.ASCII);
                            secure = true;
                        }
                        else if (command == "AUTH")
                        {
                            Say("334 UGFzc3dvcmQ6");
                            known = Encoding.UTF8.GetString(Convert.FromBase64String(reader.ReadLine() ?? "")) == password;
                            Say(known ? "235 ok" : "535 5.7.8 not accepted");
                        }
                        else if (command == "DATA")
                        {
                            Say("354 go");
                            for (line = reader.ReadLine(); line != null && line != "."; line = reader.ReadLine()) lock (lines) lines.Add(line);
                            Say("250 ok");
                        }
                        else if (command == "QUIT")
                        {
                            Say("221 bye");
                            return;
                        }
                        else Say(known ? "250 ok" : "530 5.7.0 sign in first");
                    }
                }
            }

            public void Dispose()
            {
                ServicePointManager.ServerCertificateValidationCallback = before;
                listener.Stop();
                certificate.Reset();
            }
        }
    }
}
