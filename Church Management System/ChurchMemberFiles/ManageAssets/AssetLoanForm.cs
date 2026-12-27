using System;
using System.Windows.Forms;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchMemberFiles.ManageAssets
{
    /// <summary>Lends an item to a person.</summary>
    public partial class AssetLoanForm : ChurchForm
    {
        private readonly AssetStore store;
        private readonly int assetId;

        public AssetLoanForm()
        {
            InitializeComponent();
            dtpDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
        }

        public AssetLoanForm(AssetStore store, AssetCategory category, int assetId, string item, string available) : this()
        {
            this.store = store;
            this.assetId = assetId;
            lblTitle.Text = "Lend: " + item + " (" + (available == "" ? "0" : available) + " available)";
            if (category.MobileRequired) lblMobile.Text += " *";
            Account.Try(() => txtName.AutoCompleteCustomSource.AddRange(store.MemberNames()));
        }

        /// <summary>Fills in contact details from the person's latest loan. Anything already typed stays.</summary>
        private void txtName_Leave(object sender, EventArgs e)
        {
            AssetLoan last = null;
            if (txtName.Text.Trim() == "" || !Account.Try(() => last = store.LastContact(txtName.Text)) || last == null) return;
            if (txtIdNumber.Text == "") txtIdNumber.Text = last.IdNumber;
            if (txtMobile.Text == "") txtMobile.Text = last.Mobile;
            if (txtTelephone.Text == "") txtTelephone.Text = last.Telephone;
            if (txtAddress.Text == "") txtAddress.Text = last.Address;
        }

        private void Digits_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '+' || sender == txtIdNumber);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var loan = new AssetLoan
            {
                AssetId = assetId,
                BorrowedTo = txtName.Text,
                Quantity = (int)numQuantity.Value,
                Date = dtpDate.Value,
                IdNumber = txtIdNumber.Text,
                Mobile = txtMobile.Text,
                Telephone = txtTelephone.Text,
                Address = txtAddress.Text,
                SerialNumbers = txtSerials.Text
            };
            if (Account.Try(() => store.Lend(loan))) DialogResult = DialogResult.OK;
        }
    }
}
