using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>Compares the books with a bank statement or a cash count. It can only be finished when both agree.</summary>
    public partial class ReconcileForm : ChurchForm
    {
        private readonly FinanceStore store;
        private readonly int account;
        private decimal before;

        public ReconcileForm()
        {
            InitializeComponent();
        }

        internal ReconcileForm(FinanceStore store, int account, string name) : this()
        {
            this.store = store;
            this.account = account;
            ScreenStyle.Apply(this);
            Text = "Reconcile " + name;
            dtpDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            dtpDate.Value = DateTime.Today;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (store == null || !Screens.Allowed(GetType())) return;
            Fill(sender: this, e: e);
            dtpDate.ValueChanged += Fill;
            ActiveControl = txtBalance;
        }

        private void Fill(object sender, EventArgs e)
        {
            var ticked = new HashSet<int>(Ticked());
            grid.Rows.Clear();
            Account.Try(() =>
            {
                before = store.ReconciledBalance(account);
                foreach (DataRow r in store.Unreconciled(account, dtpDate.Value).Rows)
                {
                    int row = grid.Rows.Add(ticked.Contains((int)r["ID"]), FinanceReport.Show(r["Date"]), r["Number"], r["Description"], r["Reference"] as string, FinanceReport.Show(r["Amount"]));
                    grid.Rows[row].Tag = r;
                }
            });
            Total();
        }

        private IEnumerable<int> Ticked() => Chosen().Select(r => (int)r["ID"]);

        private IEnumerable<DataRow> Chosen() => grid.Rows.Cast<DataGridViewRow>().Where(r => true.Equals(r.Cells[0].Value)).Select(r => (DataRow)r.Tag);

        private void Total()
        {
            decimal books = before + Chosen().Sum(r => (decimal)r["Amount"]);
            string text = "Reconciled before: " + FinanceChart.Money(before) + "     With the ticked records: " + FinanceChart.Money(books);
            decimal? statement = Statement(false);
            btnFinish.Enabled = statement == books;
            lblTotal.Text = text + (statement.HasValue ? "\nDifference: " + FinanceChart.Money(statement.Value - books) + (statement == books ? ". The books agree." : ".") : "\nEnter the balance on the statement, or the money you counted.");
        }

        private decimal? Statement(bool explain)
        {
            try
            {
                return FinanceStore.ReadAmount(txtBalance.Text, true);
            }
            catch (UserMessageException)
            {
                if (explain) throw;
                return null;
            }
        }

        private void txtBalance_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9') && ".,-".IndexOf(e.KeyChar) < 0;
        }

        private void txtBalance_TextChanged(object sender, EventArgs e)
        {
            if (store != null) Total();
        }

        /// <summary>Counts a tick at once, not only after leaving the line.</summary>
        private void grid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (grid.IsCurrentCellDirty) grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 0 && grid.Rows[e.RowIndex].Tag != null) Total();
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            bool tick = Chosen().Count() < grid.Rows.Count;
            foreach (DataGridViewRow row in grid.Rows) row.Cells[0].Value = tick;
            grid.RefreshEdit();
            Total();
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            if (Account.Try(() => store.Reconcile(account, dtpDate.Value, Statement(true).Value, Ticked().ToArray()))) DialogResult = DialogResult.OK;
        }
    }
}
