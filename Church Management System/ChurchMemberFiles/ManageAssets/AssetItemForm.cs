using System;
using System.Windows.Forms;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchMemberFiles.ManageAssets
{
    /// <summary>Adds an item to a category, with or without its first stock.</summary>
    public partial class AssetItemForm : ChurchForm
    {
        private readonly AssetStore store;
        private readonly AssetCategory category;

        public AssetItemForm()
        {
            InitializeComponent();
            dtpDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
        }

        public AssetItemForm(AssetStore store, AssetCategory category) : this()
        {
            this.store = store;
            this.category = category;
            Text = "New item: " + category.Name;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int code = 0;
            if (!Account.Try(() => code = store.AddItem(category.Id, txtName.Text, numQuantity.Value == 0 ? (int?)null : (int)numQuantity.Value, dtpDate.Value))) return;
            MessageBox.Show(txtName.Text.Trim() + " is saved. Its code is " + code + ".", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
    }
}
