using System;
using System.Net.Mail;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class AdminTests
    {
        private static readonly SmtpSettings Settings = SmtpSettings.Create("127.0.0.1", "9", "church@example.test", "x");

        [TestMethod]
        public void An_email_is_plain_text_to_one_person()
        {
            using (MailMessage mail = EmailSender.Create(Settings, " o'neil+1@example.test ", " Hello ", "Line 1\r\n<b>2</b>"))
            {
                Assert.AreEqual("o'neil+1@example.test", mail.To[0].Address);
                Assert.AreEqual(1, mail.To.Count);
                Assert.AreEqual("church@example.test", mail.From.Address);
                Assert.AreEqual("Hello", mail.Subject);
                Assert.AreEqual("Line 1\r\n<b>2</b>", mail.Body);
                Assert.IsFalse(mail.IsBodyHtml);
            }
        }

        [DataTestMethod]
        [DataRow("", "Hello", "Text")]
        [DataRow("name", "Hello", "Text")]
        [DataRow("name@example", "Hello", "Text")]
        [DataRow("a@example.test, b@example.test", "Hello", "Text")]
        [DataRow("Name <a@example.test>", "Hello", "Text")]
        [DataRow("a@example.test", " ", "Text")]
        [DataRow("a@example.test", "Hello\r\nBcc: b@example.test", "Text")]
        [DataRow("a@example.test", "Hello", " ")]
        public void An_incomplete_email_is_refused(string to, string subject, string body)
        {
            Assert.ThrowsException<UserMessageException>(() => EmailSender.Create(Settings, to, subject, body));
        }

        [TestMethod]
        public void Email_without_settings_is_refused()
        {
            var error = Assert.ThrowsException<UserMessageException>(() => EmailSender.Create(SmtpSettings.Create("", "", "", ""), "a@example.test", "Hello", "Text"));
            Assert.AreEqual(EmailSender.NotSetUp, error.Message);
        }

        [TestMethod]
        public void A_server_that_does_not_answer_gives_a_clear_message()
        {
            // Nothing listens on this port of this computer, so nothing can be sent.
            using (MailMessage mail = EmailSender.Create(Settings, "a@example.test", "Hello", "Text"))
            {
                var error = Assert.ThrowsException<UserMessageException>(() => EmailSender.Send(Settings, mail));
                StringAssert.Contains(error.Message, "was not sent");
            }
        }
    }
}
