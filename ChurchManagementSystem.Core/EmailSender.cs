using System;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;

namespace ChurchManagementSystem.Core
{
    /// <summary>Checks and sends one email with the email account of the church.</summary>
    public static class EmailSender
    {
        public const string NotSetUp = "Email is not set up on this computer. A System Administrator can do this under Administration > Email settings.";

        /// <summary>Checks what the person typed and builds the message as plain text.</summary>
        public static MailMessage Create(SmtpSettings settings, string to, string subject, string body)
        {
            if (!settings.IsComplete) throw new UserMessageException(NotSetUp);
            MailAddress address = SmtpSettings.Address(to);
            subject = (subject ?? "").Trim();
            if (subject.Length == 0) throw new UserMessageException("Please type a subject.");
            if (subject.IndexOfAny(new[] { '\r', '\n' }) >= 0) throw new UserMessageException("The subject must be one line.");
            if (string.IsNullOrWhiteSpace(body)) throw new UserMessageException("Please type a message.");
            return new MailMessage(new MailAddress(settings.From), address)
            {
                Subject = subject,
                SubjectEncoding = Encoding.UTF8,
                Body = body,
                BodyEncoding = Encoding.UTF8,
                // Keeps line breaks and special letters the same in every mail program.
                BodyTransferEncoding = TransferEncoding.Base64,
                IsBodyHtml = false
            };
        }

        /// <summary>Sends the message. This takes a while, so call it away from the screen.</summary>
        public static void Send(SmtpSettings settings, MailMessage message)
        {
            using (var client = new SmtpClient(settings.Host, settings.Port))
            {
                client.EnableSsl = true;
                client.Timeout = 30000;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(settings.From, settings.Password);
                try
                {
                    client.Send(message);
                }
                catch (SmtpException ex)
                {
                    Logger.Log(ex, "Email");
                    if (ex.StatusCode == SmtpStatusCode.MustIssueStartTlsFirst)
                        throw new UserMessageException("The mail server did not accept the email address or password, so nothing was sent. For Gmail, use an app password instead of the normal password.");
                    throw new UserMessageException("The email was not sent. Please check the internet connection and the address, and try again. If it keeps happening, ask your administrator to check the email settings.");
                }
            }
        }
    }
}
