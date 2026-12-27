using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>Statements on the screen, on paper, as PDF and as an Excel file.</summary>
    internal sealed class ReportsPage : FinancePage
    {
        // In the order of the list.
        private enum Kind { Income, Months, Accounts, Budget, Giving, Transactions }

        private readonly DataGridView grid = NewGrid();
        private readonly ComboBox kind = List(), year = List();
        private readonly PeriodPicker period;
        private readonly Label title = Note();
        private FinanceReport report;

        public ReportsPage(FinanceForm host) : base(host)
        {
            FlowLayoutPanel filters = Row(), actions = Row();
            kind.Items.AddRange(new object[] { "Income and expenditure", "Every month of a year", "Cash and bank", "Budget and actual", "Giving by person", "List of transactions" });
            AddField(filters, "Report", kind, 210);
            DataTable years = Store.Years();
            filters.Controls.Add(period = new PeriodPicker(years));
            AddField(filters, "Financial year", year, 150);
            Choice.Fill(year, years, years.Rows.Cast<DataRow>().Where(r => (DateTime)r["StartDate"] <= DateTime.Today).Select(r => (int?)r["ID"]).FirstOrDefault());
            if (year.SelectedIndex < 0) year.SelectedIndex = 0;
            AddButton(actions, "Save as PDF or Excel", () => FinanceExport.Save(Host, Store, Current), true);
            AddButton(actions, "Print", () => FinanceExport.Print(Store, Current, grid));
            title.Font = Theme.Heading;
            title.ForeColor = Theme.Text;
            kind.SelectedIndex = 0;
            kind.SelectedIndexChanged += (sender, e) => Reload();
            year.SelectedIndexChanged += (sender, e) => Reload();
            period.Changed += Reload;
            foreach (DataGridViewColumn c in grid.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            Arrange(grid, new Control[] { filters, actions, title });
        }

        private FinanceReport Current()
        {
            if (report == null) throw new UserMessageException("There is no report to save. Choose a report and a period first.");
            return report;
        }

        private FinanceReport Read()
        {
            // "All dates" needs two real dates for the comparison with a year earlier.
            DateTime from = period.From ?? Store.Years().Rows.Cast<DataRow>().Min(r => (DateTime)r["StartDate"]), to = period.To ?? DateTime.Today;
            if (from > to) throw new UserMessageException("The first date is after the last date.");
            int chosen = Choice.Of(year).Value;
            switch ((Kind)kind.SelectedIndex)
            {
                case Kind.Months: return Reports.MonthlyStatement(chosen);
                case Kind.Accounts: return Reports.AccountStatement(from, to);
                case Kind.Budget: return Reports.BudgetReport(chosen, DateTime.Today);
                case Kind.Giving: return Reports.Giving(from, to);
                case Kind.Transactions: return Reports.TransactionList(new FinanceFilter { From = from, To = to }, FinanceReport.Show(from) + " to " + FinanceReport.Show(to));
                default: return Reports.IncomeStatement(from, to);
            }
        }

        public override void Reload()
        {
            bool yearly = kind.SelectedIndex == (int)Kind.Months || kind.SelectedIndex == (int)Kind.Budget;
            period.Visible = !yearly;
            year.Parent.Visible = yearly;
            report = null;
            grid.Rows.Clear();
            grid.Columns.Clear();
            title.Text = "";
            if (!Account.Try(() => report = Read())) return;
            title.Text = report.Title + ", " + report.Subtitle;
            for (int i = 0; i < report.Columns.Length; i++)
            {
                DataGridViewColumn c = grid.Columns[grid.Columns.Add("c" + i, report.Columns[i])];
                c.SortMode = DataGridViewColumnSortMode.NotSortable;
                c.FillWeight = i == 0 ? 170 : 100;
                if (!report.IsNumber(i)) continue;
                c.DefaultCellStyle.Alignment = c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            // Thirteen columns of amounts need smaller letters.
            grid.DefaultCellStyle.Font = report.Columns.Length > 10 ? Theme.Small : Theme.Body;
            foreach (var row in report.Rows)
            {
                DataGridViewRow line = grid.Rows[grid.Rows.Add(row.Value.Select(v => (object)FinanceReport.Show(v == DBNull.Value ? null : v)).ToArray())];
                if (row.Key == FinanceLine.Normal) continue;
                line.DefaultCellStyle.Font = Theme.Strong;
                if (report.Columns.Length > 10) line.DefaultCellStyle.Font = Small;
                if (row.Key == FinanceLine.Heading) line.DefaultCellStyle.BackColor = Theme.Page;
            }

            grid.ClearSelection();
        }

        private static readonly Font Small = new Font("Segoe UI Semibold", 9F);
    }
}
