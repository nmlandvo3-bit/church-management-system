using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>Where the money is, and whether the books agree with the cash count or the bank statement.</summary>
    internal sealed class AccountsPage : FinancePage
    {
        private readonly DataGridView grid = NewGrid(), done = NewGrid();
        private readonly Label note = Note(), heading = Note();

        public AccountsPage(FinanceForm host) : base(host)
        {
            FlowLayoutPanel actions = Row(), below = Row();
            if (CanChange)
            {
                AddButton(actions, "Reconcile", Reconcile, true);
                AddButton(actions, "Transfer", () =>
                {
                    if (FinanceDialogs.Transaction(Host, Store, FinanceKind.Transfer) != null) Reload();
                });
                AddButton(actions, "Add account", () => Ask(FinanceDialogs.FinanceAccount(Store, null)));
                AddButton(actions, "Change account", Change);
            }

            AddButton(actions, "Show records", () =>
            {
                DataRow r = Need(grid, "an account");
                if (r != null) Host.Open(FinanceView.Transactions, new FinanceFilter { AccountID = (int)r["ID"] });
            });
            if (CanManage) AddButton(below, "Undo newest reconciliation", Undo);
            below.Padding = new Padding(0, Theme.Px(8), 0, 0);
            heading.Font = Theme.Heading;
            heading.ForeColor = Theme.Text;
            heading.Height = Theme.Px(40);
            var history = new Panel { Height = Theme.Px(230) };
            done.Dock = DockStyle.Fill;
            heading.Dock = DockStyle.Top;
            below.Dock = DockStyle.Bottom;
            history.Controls.Add(done);
            history.Controls.Add(heading);
            history.Controls.Add(below);
            Arrange(grid, new Control[] { actions }, history, note);
            grid.SelectionChanged += (sender, e) => ShowHistory();
        }

        public override void Reload()
        {
            Account.Try(() =>
            {
                DataTable table = Store.AccountList();
                Show(grid, table, "Name:140", "Type:80", "Balance=Balance (E):100", "Reconciled=Reconciled (E):100", "Open=Not reconciled:90", "LastStatement=Last statement:90", "State:60");
                note.Text = "In all accounts: " + FinanceChart.Money(table.Rows.Cast<DataRow>().Sum(r => (decimal)r["Balance"])) + ".";
            });
            ShowHistory();
        }

        private void ShowHistory()
        {
            DataRow r = Line(grid);
            heading.Text = r == null ? "" : "Reconciliations of " + r["Name"];
            if (r == null) done.DataSource = null;
            else Account.Try(() => Show(done, Store.Reconciliations((int)r["ID"]), "StatementDate=Statement date:90", "StatementBalance=Balance (E):90", "Records:70", "CompletedBy=Completed by:120", "CompletedAt=Completed on:90"));
        }

        private void Change()
        {
            DataRow r = Need(grid, "an account");
            if (r != null) Ask(FinanceDialogs.FinanceAccount(Store, r));
        }

        private void Reconcile()
        {
            DataRow r = Need(grid, "an account");
            if (r != null) Ask(new ReconcileForm(Store, (int)r["ID"], (string)r["Name"]));
        }

        private void Undo()
        {
            if (done.Rows.Count == 0)
            {
                MessageBox.Show("This account has no reconciliations.", Host.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataRow r = ((DataRowView)done.Rows[0].DataBoundItem).Row;
            if (Sure("The reconciliation of " + FinanceReport.Show(r["StatementDate"]) + " will be removed. Its records can be ticked again. No amounts change.")) Do(() => Store.UndoReconciliation((int)r["ID"]));
        }
    }
}
