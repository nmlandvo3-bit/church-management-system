using System;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.SendMailFiles
{
    /// <summary>Sends an email to one person with the email account of the church.</summary>
    public partial class MailForm : ChurchForm
    {
        private readonly SmtpSettings settings = SmtpSettings.Load();
        private bool sending;

        public MailForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            lblStatus.ForeColor = Theme.TextMuted;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            if (settings.IsComplete) lblStatus.Text = "From " + settings.From;
            else
            {
                btnSend.Enabled = false;
                lblStatus.ForeColor = Theme.Danger;
                lblStatus.Text = EmailSender.NotSetUp;
            }

            Account.Try(() => txtTo.AutoCompleteCustomSource.AddRange(new MemberStore(Session.ConnectionString).EmailAddresses()));
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            MailMessage message = null;
            if (sending || !Account.Try(() => message = EmailSender.Create(settings, txtTo.Text, txtSubject.Text, txtMessage.Text))) return;
            Exception problem = null;
            Busy(true);
            using (message)
            {
                try
                {
                    await Task.Run(() => EmailSender.Send(settings, message));
                }
                catch (Exception ex)
                {
                    problem = ex;
                }
            }

            Busy(false);
            if (!Account.Try(() => { if (problem != null) throw problem; })) return;
            Account.Try(() => new UserStore(Session.ConnectionString).Audit("Email sent", "To: " + txtTo.Text.Trim()));
            MessageBox.Show("The email was sent.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void Busy(bool busy)
        {
            sending = busy;
            UseWaitCursor = busy;
            foreach (Control control in Controls) control.Enabled = !busy;
            lblStatus.Text = busy ? "Sending..." : "From " + settings.From;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Closing now would leave the person unsure whether the email was sent.
            if (sending && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
