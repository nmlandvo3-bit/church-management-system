using System;
using System.Windows.Forms;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    /// <summary>Lets a person who forgot their password choose a new one with their recovery code.</summary>
    public partial class RecoveryForm : ChurchForm
    {
        public RecoveryForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var store = new UserStore(Session.ConnectionString);
            if (!Account.Try(() => store.CheckRecoveryCode(txtUser.Text, txtCode.Text))) return;
            using (var form = new NewPasswordForm(password => store.Recover(txtUser.Text, txtCode.Text, password)))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
            }

            MessageBox.Show("Your password was changed. Please sign in with the new one.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}
