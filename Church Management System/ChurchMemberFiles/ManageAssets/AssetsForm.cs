using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Church_Management_System.Security;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchMemberFiles.ManageAssets
{
    /// <summary>Items, stock, loans, returns and damage for every asset category.</summary>
    public partial class AssetsForm : ChurchForm
    {
        private readonly AssetStore store = new AssetStore(Session.ConnectionString);

        public AssetsForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
        }

        private AssetView View => (AssetView)tabs.SelectedIndex;
        private AssetCategory Category => (AssetCategory)cmbCategory.SelectedItem;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            Account.Try(() => cmbCategory.Items.AddRange(store.Categories().ToArray()));
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            Reload();
        }

        private void Reload()
        {
            if (Category == null) return;
            int? selected = SelectedId();
            Account.Try(() =>
            {
                grid.DataSource = store.List(View, Category.Id, txtSearch.Text);
                AssetTotals totals = store.Totals(Category.Id);
                lblTotals.Text = (grid.Rows.Count == 0 ? "No records found.   " : "") + "All " + Category.Name.ToLowerInvariant() + ":  " + totals.Available + " available,  " +
                    totals.OnLoan + " on loan,  " + totals.Damaged + " damaged,  " + totals.Returned + " returned so far";
            });

            if (grid.Columns.Contains("ID")) grid.Columns["ID"].Visible = false;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.ValueType == typeof(DateTime)) column.DefaultCellStyle.Format = "yyyy-MM-dd";
                if (column.Name == "Item" || column.Name == "Address" || column.Name.EndsWith(" by")) column.FillWeight = 160;
                if (column.ValueType == typeof(int)) column.FillWeight = 60;
            }

            foreach (DataGridViewRow row in grid.Rows)
            {
                if ((int)row.Cells["ID"].Value != selected) continue;
                grid.CurrentCell = row.Cells[1];
                break;
            }

            ShowButtons();
        }

        private void ShowButtons()
        {
            bool change = Session.Can(Area.Assets, AccessLevel.Change), delete = Session.Can(Area.Assets, AccessLevel.Delete), items = View == AssetView.Items;
            btnNew.Visible = btnStock.Visible = btnLend.Visible = btnDamage.Visible = change && items;
            btnReturn.Visible = change && View == AssetView.Loans;
            btnRemoveStock.Visible = delete && items;
            btnDelete.Visible = btnDeleteAll.Visible = delete && View != AssetView.History;
            btnDelete.Text = items ? "Delete item" : "Delete record";
            btnDeleteAll.Text = items ? "Remove all stock" : "Delete all";
        }

        private int? SelectedId()
        {
            return grid.CurrentRow == null || !grid.Columns.Contains("ID") ? (int?)null : (int)grid.CurrentRow.Cells["ID"].Value;
        }

        private bool Selected(out int id)
        {
            id = SelectedId() ?? 0;
            if (id != 0) return true;
            MessageBox.Show("Please choose a line in the list first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private string Cell(string column)
        {
            return Convert.ToString(grid.CurrentRow.Cells[column].Value);
        }

        private bool Sure(string question)
        {
            return MessageBox.Show(question, Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK;
        }

        private void Open(Form form)
        {
            using (form)
            {
                if (form.ShowDialog(this) == DialogResult.OK) Reload();
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (Category != null) Open(new AssetItemForm(store, Category));
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            if (Selected(out int id)) Open(new AssetQuantityForm("Add stock: " + Cell("Item"), "Registered date", null, false, (quantity, date, text) => store.AddStock(id, quantity, date)));
        }

        private void btnLend_Click(object sender, EventArgs e)
        {
            if (Selected(out int id)) Open(new AssetLoanForm(store, Category, id, Cell("Item"), Cell("Available")));
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (!Selected(out int id)) return;
            Open(new AssetQuantityForm("Return: " + Cell("Item") + " from " + Cell("Borrowed by") + " (" + Cell("Still out") + " still out)", "Return date",
                "Missing serial numbers", Category.MissingSerialsRequired, (quantity, date, text) => store.Return(id, quantity, date, text)));
        }

        private void btnDamage_Click(object sender, EventArgs e)
        {
            if (Selected(out int id)) Open(new AssetQuantityForm("Record damage: " + Cell("Item"), "Date", "Damaged serial numbers", true, (quantity, date, text) => store.RecordDamage(id, quantity, date, text)));
        }

        private void btnRemoveStock_Click(object sender, EventArgs e)
        {
            if (!Selected(out int id) || !Sure("Remove the stock of " + Cell("Item") + "? The item and its code stay.")) return;
            if (Account.Try(() => store.RemoveStock(Category.Id, id))) Reload();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!Selected(out int id)) return;
            string note = View == AssetView.Items ? "" : " The available quantity does not change.";
            if (!Sure("The record of " + Cell("Item") + " will be deleted." + note)) return;
            if (Account.Try(() => { if (View == AssetView.Items) store.DeleteItem(id); else store.Delete(View, id); })) Reload();
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            bool items = View == AssetView.Items;
            string name = Category?.Name.ToLowerInvariant();
            if (name == null || !Sure(items
                ? "Remove the stock of ALL " + name + "? The items and their codes stay."
                : "ALL records on the tab \"" + tabs.SelectedTab.Text + "\" for " + name + " will be deleted, also those hidden by the search.")) return;
            if (Account.Try(() => { if (items) store.RemoveStock(Category.Id, null); else store.DeleteAll(View, Category.Id); })) Reload();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (grid.Rows.Count == 0) return;
            new GridPrinter
            {
                Title = Church.Name + " " + Category.Name + ": " + tabs.SelectedTab.Text,
                SubTitle = "Date: " + DateTime.Today.ToString("yyyy-MM-dd"),
                Footer = Church.Name + " Document"
            }.Print(grid);
        }
    }
}
