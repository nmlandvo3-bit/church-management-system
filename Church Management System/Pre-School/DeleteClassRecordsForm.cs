using System;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;

namespace Church_Management_System.Pre_School
{
    /// <summary>Deletes many class records at once, after the person has typed their own password.</summary>
    public partial class DeleteClassRecordsForm : ChurchForm
    {
        private readonly Func<string> delete;

        public DeleteClassRecordsForm() : this("", () => "")
        {
        }

        /// <param name="delete">Deletes the records and returns the message to show.</param>
        public DeleteClassRecordsForm(string question, Func<string> delete)
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            lblTitle.Text = question;
            this.delete = delete;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Account.Confirm(txtPassword.Text)) return;
            string message = "";
            if (!Account.Try(() => message = delete())) return;
            MessageBox.Show(message, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
    }
}
