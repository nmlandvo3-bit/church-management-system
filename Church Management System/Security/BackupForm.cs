using System;
using System.Data;
using System.Windows.Forms;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    public partial class BackupForm : ChurchForm
    {
        public BackupForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            lblBackup.Font = lblRestore.Font = Theme.Body;
            ShowLast();
            txtFolder.Text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Church Backups");
        }

        private void ShowLast()
        {
            Account.Try(() =>
            {
                DateTime? last = new BackupStore(Session.ConnectionString).LastBackup();
                lblLast.Text = last == null ? "No backup has been made with this program yet." : "Last backup: " + last.Value.ToString("yyyy-MM-dd HH:mm");
                lblLast.ForeColor = last == null || last < DateTime.Today.AddDays(-7) ? Theme.Danger : Theme.TextMuted;
            });
        }

        private void btnFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog { SelectedPath = txtFolder.Text })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) txtFolder.Text = dialog.SelectedPath;
            }
        }

        private void btnFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog { Filter = "Church backups (*.bak)|*.bak", InitialDirectory = txtFolder.Text })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) txtFile.Text = dialog.FileName;
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            string file = null;
            if (!Busy(() => file = new BackupStore(Session.ConnectionString).Create(txtFolder.Text))) return;
            ShowLast();
            MessageBox.Show("The backup was made and checked:\n\n" + file, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (txtFile.Text == "")
            {
                MessageBox.Show("Please choose a backup file first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!Account.Confirm(txtPassword.Text)) return;
            if (MessageBox.Show("Everything entered since this backup was made will be replaced:\n\n" + txtFile.Text + "\n\nContinue?",
                Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;

            string safety = null;
            if (!Busy(() => safety = new BackupStore(Session.ConnectionString).Restore(txtFile.Text, txtFolder.Text))) return;
            MessageBox.Show("The backup was restored. The data it replaced is saved in:\n\n" + safety + "\n\nThe program will now close. Please open it and sign in again.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }

        private bool Busy(Action action)
        {
            UseWaitCursor = true;
            Enabled = false;
            try
            {
                return Account.Try(action);
            }
            finally
            {
                Enabled = true;
                UseWaitCursor = false;
            }
        }
    }
}
