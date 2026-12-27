using System;
using System.Windows.Forms;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    /// <summary>The signed-in person changes their own password, user name or recovery code. Each needs the current password.</summary>
    public partial class AccountForm : ChurchForm
    {
        private readonly UserStore store = new UserStore(Session.ConnectionString);

        public AccountForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            lblNewTitle.Font = lblNameTitle.Font = Theme.Heading;
            ShowUser();
        }

        private void ShowUser()
        {
            lblUser.Text = "Signed in as " + Session.Username + ", " + Session.Role;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtNew.Text != txtRepeat.Text)
            {
                MessageBox.Show("The two new passwords are not the same.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Account.Try(() => store.ChangePassword(Session.Username, txtPassword.Text, txtNew.Text))) Done("Your password was changed.");
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (!Account.Try(() => store.Rename(Session.Username, txtPassword.Text, name))) return;
            Session.Renamed(name);
            ShowUser();
            Done("Your user name is now " + name + ".");
        }

        private void btnCode_Click(object sender, EventArgs e)
        {
            if (!Account.Confirm(txtPassword.Text)) return;
            Account.ShowNewRecoveryCode();
            txtPassword.Clear();
        }

        private void Done(string message)
        {
            foreach (Control control in Controls)
                if (control is TextBox box) box.Clear();
            MessageBox.Show(message, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
