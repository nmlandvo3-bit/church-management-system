using System;
using System.Data;
using System.Windows.Forms;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    /// <summary>Covers every monitor until the signed-in person types their password.</summary>
    public partial class LockForm : ChurchForm
    {
        private bool unlocked;

        public LockForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            BackColor = Theme.Navy;
            panel1.BackColor = Theme.Surface;
            lblLocked.Font = Theme.Title;
            lblLocked.Height = Theme.Px(30);
            foreach (Control control in new Control[] { lblLocked, lblUser, txtPassword, btnOk, btnExit }) control.Parent = panel1;
            lblUser.Text = "Password for " + Session.Username;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            FormBorderStyle = FormBorderStyle.None;
            TopMost = true;
            Bounds = SystemInformation.VirtualScreen;
            System.Drawing.Rectangle main = Screen.PrimaryScreen.Bounds;
            panel1.Location = new System.Drawing.Point(main.X - Left + (main.Width - panel1.Width) / 2, main.Y - Top + (main.Height - panel1.Height) / 2);
            ActiveControl = txtPassword;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!unlocked && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
            base.OnFormClosing(e);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            unlocked = Account.Confirm(txtPassword.Text);
            txtPassword.Clear();
            if (unlocked) Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Anything that was not saved will be lost. Close the program?", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            unlocked = true;
            Application.Exit();
        }
    }
}
