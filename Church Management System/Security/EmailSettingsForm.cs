using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    /// <summary>An administrator enters the email account that the program sends from, and tries it.</summary>
    public partial class EmailSettingsForm : ChurchForm
    {
        private readonly EmailSettingsStore store = new EmailSettingsStore(Session.ConnectionString);
        private SmtpSettings saved;
        private bool sending;

        public EmailSettingsForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            lblGmailTitle.Font = Theme.Heading;
            lblStatus.Font = Theme.Strong;
            lblKeep.Font = Theme.Small;
            lblKeep.ForeColor = lblNote.ForeColor = Theme.TextMuted;
            lnkGoogle.LinkColor = lnkGoogle.ActiveLinkColor = Theme.Accent;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Screens.Allowed(GetType())) ShowSaved();
        }

        private void ShowSaved()
        {
            saved = SmtpSettings.Load();
            txtEmail.Text = saved.From;
            txtPassword.Clear();
            txtServer.Text = saved.Host;
            txtPort.Text = saved.Port.ToString();
            lblStatus.Text = saved.IsComplete ? "Email is set up on this computer." : "Email is not set up on this computer yet.";
            lblKeep.Text = saved.IsComplete ? "A password is saved. Leave this empty to keep it." : "";
            btnRemove.Enabled = saved.IsComplete;
        }

        private SmtpSettings Typed()
        {
            return SmtpSettings.Check(saved, txtEmail.Text, txtPassword.Text, txtServer.Text, txtPort.Text);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Account.Try(() => store.Save(Typed()))) return;
            ShowSaved();
            MessageBox.Show("The email settings are saved.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("This computer will no longer send email, and the saved password is removed.", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            if (Account.Try(store.Remove)) ShowSaved();
        }

        /// <summary>Sends an email from the typed account to itself. Nothing is saved.</summary>
        private async void btnTest_Click(object sender, EventArgs e)
        {
            SmtpSettings typed = null;
            MailMessage message = null;
            if (sending || !Account.Try(() =>
            {
                store.RequireAccess();
                typed = Typed();
                message = EmailSender.Create(typed, typed.From, "Test from the church program", "Email works. This message was sent by the Church Management System to test its settings.");
            })) return;

            Exception problem = null;
            Busy(true);
            using (message)
            {
                try
                {
                    await Task.Run(() => EmailSender.Send(typed, message));
                }
                catch (Exception ex)
                {
                    problem = ex;
                }
            }

            Busy(false);
            if (!Account.Try(() => { if (problem != null) throw problem; })) return;
            MessageBox.Show("A test email was sent to " + typed.From + ". Please check that it has arrived, and then choose Save.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Busy(bool busy)
        {
            sending = busy;
            UseWaitCursor = busy;
            foreach (Control control in Controls) control.Enabled = !busy;
            btnRemove.Enabled = !busy && saved.IsComplete;
            btnTest.Text = busy ? "Sending..." : "Send a test email";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (sending && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
            base.OnFormClosing(e);
        }

        private void lnkGoogle_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Account.Try(() =>
            {
                try
                {
                    Process.Start("https://myaccount.google.com/apppasswords")?.Dispose();
                }
                catch (Win32Exception)
                {
                    throw new UserMessageException("The web browser could not be opened. Go to myaccount.google.com/apppasswords yourself.");
                }
            });
        }
    }
}
