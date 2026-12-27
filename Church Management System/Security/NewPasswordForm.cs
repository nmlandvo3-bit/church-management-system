using System;
using System.Data;
using System.Windows.Forms;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    /// <summary>Asks for a new password twice and saves it with the given action.</summary>
    public partial class NewPasswordForm : ChurchForm
    {
        private readonly Action<string> save;

        public NewPasswordForm(Action<string> save)
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            this.save = save;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (txtNew.Text != txtRepeat.Text)
            {
                MessageBox.Show("The two passwords are not the same.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Account.Try(() => save(txtNew.Text))) DialogResult = DialogResult.OK;
        }
    }
}
