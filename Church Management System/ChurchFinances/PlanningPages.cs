using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>The plan of a financial year next to what really came in and went out.</summary>
    internal sealed class BudgetsPage : FinancePage
    {
        private readonly DataGridView grid = NewGrid();
        private readonly ComboBox year = List();
        private readonly Label note = Note();

        public BudgetsPage(FinanceForm host) : base(host)
        {
            FlowLayoutPanel actions = Row(), filters = Row();
            if (CanChange)
            {
                AddButton(actions, "Set budget", SetBudget, true);
                AddButton(actions, "Copy from another year", Copy);
            }

            AddButton(actions, "Save as PDF or Excel", () => FinanceExport.Save(Host, Store, () => Reports.BudgetReport(Year, DateTime.Today)));
            AddField(filters, "Financial year", year, 160);
            DataTable years = Store.Years();
            Choice.Fill(year, years, years.Rows.Cast<DataRow>().Where(r => (DateTime)r["StartDate"] <= DateTime.Today).Select(r => (int?)r["ID"]).FirstOrDefault());
            if (year.SelectedIndex < 0) year.SelectedIndex = 0;
            year.SelectedIndexChanged += (sender, e) => Reload();
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0 && CanChange) SetBudget();
            };
            grid.CellFormatting += (sender, e) =>
            {
                if (grid.Columns[e.ColumnIndex].Name == "State" && "Over budget".Equals(e.Value)) e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = Theme.Danger;
            };
            Arrange(grid, new Control[] { actions, filters }, note);
        }

        private int Year => Choice.Of(year).Value;

        public override void Reload()
        {
            Account.Try(() =>
            {
                DataTable table = Reports.Budgets(Year, DateTime.Today);
                Show(grid, table, "Kind:60", "Category:140", "Budget=Budget (E):90", "Expected=Expected so far (E):110", "Actual=Actual (E):90", "Left=Left (E):90", "Used=Used %:60", "State:90");
                grid.Columns["Used"].DefaultCellStyle.Format = "0.0";
                decimal Sum(string kind) => table.Rows.Cast<DataRow>().Where(r => (string)r["Kind"] == kind && !r.IsNull("Budget")).Sum(r => (decimal)r["Budget"]);
                decimal income = Sum("Income"), expenses = Sum("Expense");
                note.Text = "Planned income " + FinanceChart.Money(income) + ", planned expenses " + FinanceChart.Money(expenses) + ", planned " + (income < expenses ? "deficit " : "surplus ") + FinanceChart.Money(Math.Abs(income - expenses)) + ".";
            });
        }

        private void SetBudget()
        {
            DataRow r = Need(grid, "a category");
            if (r != null) Ask(FinanceDialogs.Budget(Store, Year, r));
        }

        private void Copy()
        {
            DataTable others = null;
            if (!Account.Try(() => others = Store.Years())) return;
            foreach (DataRow r in others.Rows.Cast<DataRow>().Where(r => (int)r["ID"] == Year).ToArray()) others.Rows.Remove(r);
            Ask(FinanceDialogs.CopyBudgets(Store, others, Year));
        }
    }

    /// <summary>Rent, salaries and other amounts that come back. They are recorded with one click when they are due.</summary>
    internal sealed class RecurringPage : FinancePage
    {
        private readonly DataGridView grid = NewGrid();
        private readonly Label note = Note();
        private readonly Button due;

        public RecurringPage(FinanceForm host) : base(host)
        {
            FlowLayoutPanel actions = Row();
            if (CanChange)
            {
                due = AddButton(actions, "Record due items", Record, true);
                AddButton(actions, "Add recurring expense", () => New(FinanceKind.Expense));
                AddButton(actions, "Add recurring income", () => New(FinanceKind.Income));
                AddButton(actions, "Skip next date", Skip);
                AddButton(actions, "Stop or resume", Switch);
            }

            Arrange(grid, new Control[] { actions }, note);
        }

        public override void Reload()
        {
            Account.Try(() =>
            {
                DataTable table = Store.Recurring();
                table.Columns.Add("State", typeof(string));
                foreach (DataRow r in table.Rows)
                {
                    bool ended = !r.IsNull("EndDate") && (DateTime)r["NextDate"] > (DateTime)r["EndDate"];
                    r["State"] = !(bool)r["IsActive"] ? "Stopped" : ended ? "Finished" : (DateTime)r["NextDate"] <= DateTime.Today ? "Due" : "Waiting";
                }

                Show(grid, table, "Description:150", "Kind:65", "Category:110", "Account:110", "Frequency=Repeated:80", "NextDate=Next date:85", "EndDate=Last date:85", "Amount=Amount (E):90", "State:70");
                int count = Store.Due(DateTime.Today);
                if (due != null) due.Enabled = count > 0;
                note.Text = table.Rows.Count == 0 ? "No recurring items yet." : count == 0 ? "Nothing is due today." : count == 1 ? "1 item is due." : count + " items are due.";
            });
        }

        private void New(FinanceKind kind)
        {
            Form form = null;
            if (Account.Try(() => form = FinanceDialogs.Recurring(Store, kind))) Ask(form);
        }

        private void Record()
        {
            string[] names = ((DataTable)grid.DataSource).Rows.Cast<DataRow>().Where(r => (string)r["State"] == "Due").Select(r => r["Description"] + ", " + FinanceChart.Money((decimal)r["Amount"]) + ", from " + FinanceReport.Show(r["NextDate"])).ToArray();
            if (!Sure("These are recorded now, once for every date that has passed:\n\n" + string.Join("\n", names.Take(15)) + (names.Length > 15 ? "\nand " + (names.Length - 15) + " more" : ""))) return;
            Do(() =>
            {
                int saved = Store.RecordDue(DateTime.Today, out string problems);
                MessageBox.Show((saved == 1 ? "1 record was saved." : saved + " records were saved.") + (problems == "" ? "" : "\n\nNot recorded:\n" + problems), Host.Text, MessageBoxButtons.OK, problems == "" ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            });
        }

        private void Skip()
        {
            DataRow r = Need(grid, "an item");
            if (r != null && Sure(r["Description"] + " will not be recorded for " + FinanceReport.Show(r["NextDate"]) + ".")) Do(() => Store.SkipRecurring((int)r["ID"]));
        }

        private void Switch()
        {
            DataRow r = Need(grid, "an item");
            if (r != null) Do(() => Store.SetRecurring((int)r["ID"], !(bool)r["IsActive"]));
        }
    }
}
