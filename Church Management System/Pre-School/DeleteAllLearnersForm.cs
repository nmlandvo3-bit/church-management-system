using System;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Pre_School
{
    /// <summary>Deletes every learner, with the parents and guardians, after the person has typed their own password.</summary>
    public partial class DeleteAllLearnersForm : ChurchForm
    {
        public DeleteAllLearnersForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Account.Confirm(txtPassword.Text)) return;
            int count = 0;
            if (!Account.Try(() => count = new LearnerStore(Session.ConnectionString).DeleteAll())) return;
            MessageBox.Show(count + " learner records were deleted, with the details of the parents and guardians.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
    }
}
