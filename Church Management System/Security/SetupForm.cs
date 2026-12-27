using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    /// <summary>Shown once on a computer without a church database. Creates one with its first administrator, empty or with made-up examples.</summary>
    public partial class SetupForm : ChurchForm
    {
        private bool working;

        public SetupForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            lblTitle.Font = Theme.Heading;
            lblRule.Font = Theme.Small;
            lblRule.ForeColor = lblStatus.ForeColor = Theme.TextMuted;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (working) return;
            if (txtPassword.Text != txtRepeat.Text)
            {
                MessageBox.Show("The two passwords are not the same.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool examples = chkExamples.Checked;
            string church = txtChurch.Text, user = txtUser.Text, password = txtPassword.Text;
            Exception problem = null;
            Busy(true);
            try
            {
                await Task.Run(() => new DatabaseSetup(Session.ConnectionString).Create(church, user, password, examples));
            }
            catch (Exception ex)
            {
                problem = ex;
            }

            Busy(false);
            if (!Account.Try(() => { if (problem != null) throw problem; })) return;
            Church.Forget();
            MessageBox.Show("The church database is ready. Please sign in now. You will get a recovery code: write it down.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        private void Busy(bool busy)
        {
            working = busy;
            UseWaitCursor = busy;
            foreach (Control control in Controls) control.Enabled = !busy || control is Label;
            lblStatus.Text = busy ? chkExamples.Checked ? "Creating the database and the examples..." : "Creating the database..." : "";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (working && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
