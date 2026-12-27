using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>The finances of one financial year at a glance. Every figure is read from the records.</summary>
    internal sealed class FinanceDashboardPage : FinancePage
    {
        private readonly Cards cards = new Cards();
        private int? year;

        public FinanceDashboardPage(FinanceForm host) : base(host)
        {
            Padding = new Padding(0);
            Controls.Add(cards);
        }

        public override void Reload()
        {
            DataTable years = null, budgets = null;
            DataRow chosen = null;
            FinanceOverview o = null;
            FinanceFigures months = null;
            DateTime from = DateTime.Today, to = from;
            if (!Account.Try(() =>
            {
                years = Store.Years();
                chosen = years.Rows.Cast<DataRow>().FirstOrDefault(r => (int)r["ID"] == year) ?? years.Rows.Cast<DataRow>().FirstOrDefault(r => (DateTime)r["StartDate"] <= DateTime.Today) ?? years.Rows[0];
                year = (int)chosen["ID"];
                from = (DateTime)chosen["StartDate"];
                to = (DateTime)chosen["EndDate"];
                // An unfinished year is compared with the same part of the year before.
                if (DateTime.Today >= from && DateTime.Today < to) to = DateTime.Today;
                o = Reports.Overview(from, to, DateTime.Today);
                months = Reports.Figures(year.Value);
                budgets = Reports.Budgets(year.Value, DateTime.Today);
            })) return;

            cards.Clear();
            var list = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Body, Width = Theme.Px(170), AccessibleName = "Financial year" };
            foreach (DataRow r in years.Rows) list.Items.Add(new Choice { ID = (int)r["ID"], Name = "Financial year " + r["Name"] });
            list.SelectedItem = list.Items.Cast<Choice>().First(c => c.ID == year);
            list.SelectedIndexChanged += (sender, e) =>
            {
                year = Choice.Of(list);
                BeginInvoke(new Action(Reload));
            };
            cards.Shortcuts.Add(list);
            if (CanChange)
            {
                Shortcut("Add income", () => FinanceDialogs.Transaction(Host, Store, FinanceKind.Income));
                Shortcut("Add expense", () => FinanceDialogs.Transaction(Host, Store, FinanceKind.Expense));
                Shortcut("Transfer", () => FinanceDialogs.Transaction(Host, Store, FinanceKind.Transfer));
            }

            Tile("Income", o.Income, Compared(o.Income, o.IncomeBefore), FinanceView.Transactions, Filter(from, to, FinanceKind.Income));
            Tile("Expenses", o.Expenses, Compared(o.Expenses, o.ExpensesBefore), FinanceView.Transactions, Filter(from, to, FinanceKind.Expense));
            Tile(o.Income < o.Expenses ? "Deficit" : "Surplus", o.Income - o.Expenses, "Income minus expenses", FinanceView.Reports, null);
            Tile("In all accounts", o.Balance, "Today, in " + o.Accounts.Count + (o.Accounts.Count == 1 ? " account" : " accounts"), FinanceView.Accounts, null);

            cards.Items.Add(new FinanceChart(months) { Height = Theme.Px(320) });
            cards.Items.Add(Notices(o));
            cards.Items.Add(Bars("Income by category", o.IncomeByCategory, Theme.Income, "No income is recorded in this period.", s => Host.Open(FinanceView.Transactions, Filter(from, to, FinanceKind.Income, s.ID))));
            cards.Items.Add(Bars("Expenses by category", o.ExpensesByCategory, Theme.Expense, "No expenses are recorded in this period.", s => Host.Open(FinanceView.Transactions, Filter(from, to, FinanceKind.Expense, s.ID))));
            cards.Items.Add(Bars("Money in accounts today", o.Accounts, Theme.Income, "There are no accounts yet.", s => Host.Open(FinanceView.Accounts)));
            var budget = new BudgetCard(budgets) { Heading = "Expense budgets, highest use first" };
            budget.Height = budget.WantedHeight;
            cards.Items.Add(budget);
            cards.Apply();
        }

        private static FinanceFilter Filter(DateTime from, DateTime to, FinanceKind kind, int? category = null)
        {
            return new FinanceFilter { From = from, To = to, Kind = kind, CategoryID = category, Status = "Posted" };
        }

        private static string Compared(decimal now, decimal before)
        {
            if (before == 0) return "Nothing recorded a year earlier";
            decimal change = Math.Round(100 * (now - before) / before, 1);
            return change == 0 ? "Same as a year earlier" : FinanceReport.Show(Math.Abs(change)).Replace(".00", "").TrimEnd('0').TrimEnd('.') + "% " + (change > 0 ? "more" : "less") + " than a year earlier";
        }

        private void Shortcut(string text, Func<string> open)
        {
            var button = new FlatButton { Text = text, Icon = "\uE710", Outlined = true, BackColor = Theme.Surface, ForeColor = Theme.Accent, Hover = Color.FromArgb(0xE4, 0xF1, 0xEF), Font = Theme.Strong };
            button.Width = Theme.Px(62) + TextRenderer.MeasureText(text, Theme.Strong).Width;
            button.Click += (sender, e) =>
            {
                if (open() != null) Reload();
            };
            cards.Shortcuts.Add(button);
        }

        private void Tile(string label, decimal amount, string note, FinanceView view, FinanceFilter filter)
        {
            var tile = new FigureTile(label, FinanceChart.Money(amount), note);
            tile.Click += (sender, e) => Host.Open(view, filter);
            cards.Tiles.Add(tile);
        }

        private static BarCard Bars(string heading, IReadOnlyList<FinanceSlice> slices, Color color, string empty, Action<FinanceSlice> open)
        {
            // More than seven bars are hard to compare, so the smallest are taken together.
            List<FinanceSlice> shown = slices.Take(slices.Count > 8 ? 7 : 8).ToList();
            var rows = shown.Select(s => new KeyValuePair<string, decimal>(s.Name, s.Amount)).ToList();
            if (slices.Count > shown.Count) rows.Add(new KeyValuePair<string, decimal>("Other (" + (slices.Count - shown.Count) + ")", slices.Skip(shown.Count).Sum(s => s.Amount)));
            var card = new BarCard(rows, FinanceChart.Money) { Heading = heading, Color = color, Empty = empty };
            card.Height = card.WantedHeight;
            card.RowChosen += i =>
            {
                if (i < shown.Count) open(shown[i]);
            };
            return card;
        }

        private NoticeCard Notices(FinanceOverview o)
        {
            var card = new NoticeCard { Heading = "Needs attention", Height = Theme.Px(320) };
            if (o.Pending > 0) card.Add((o.Pending == 1 ? "1 expense waits" : o.Pending + " expenses wait") + " for approval, " + FinanceChart.Money(o.PendingAmount), () => Host.Open(FinanceView.Transactions, new FinanceFilter { Status = "Pending" }));
            if (o.Due > 0) card.Add(o.Due == 1 ? "1 recurring item is due" : o.Due + " recurring items are due", () => Host.Open(FinanceView.Recurring));
            foreach (string name in o.OverBudget) card.Add("Over budget: " + name, () => Host.Open(FinanceView.Budgets));
            foreach (FinanceSlice account in o.Accounts.Where(a => a.Amount < 0)) card.Add("Below zero: " + account.Name, () => Host.Open(FinanceView.Accounts));
            return card;
        }

        private sealed class Cards : CardsView
        {
        }
    }
}
