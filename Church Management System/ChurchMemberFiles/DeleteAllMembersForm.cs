using System;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchMemberFiles
{
    /// <summary>Deletes every member after the person has typed their own password.</summary>
    public partial class DeleteAllMembersForm : ChurchForm
    {
        public DeleteAllMembersForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Account.Confirm(txtPassword.Text)) return;
            int count = 0;
            if (!Account.Try(() => count = new MemberStore(Session.ConnectionString).DeleteAll())) return;
            MessageBox.Show(count + " member records were deleted.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
    }
}
