using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace ChurchManagementSystem.Core
{
    public enum FinanceLine { Normal, Heading, Total }

    /// <summary>A table ready for the screen, paper, PDF or Excel. Amounts stay decimal until they are shown.</summary>
    public sealed class FinanceReport
    {
        public string Title { get; internal set; }
        public string Subtitle { get; internal set; }
        public string[] Columns { get; internal set; }
        public List<KeyValuePair<FinanceLine, object[]>> Rows { get; } = new List<KeyValuePair<FinanceLine, object[]>>();

        internal void Add(FinanceLine line, params object[] cells) => Rows.Add(new KeyValuePair<FinanceLine, object[]>(line, cells));

        /// <summary>True for columns that hold amounts or counts.</summary>
        public bool IsNumber(int column) => Rows.Any(r => column < r.Value.Length && (r.Value[column] is decimal || r.Value[column] is int));

        public static string Show(object value)
        {
            switch (value)
            {
                case null: return "";
                case decimal amount: return amount.ToString("#,##0.00", CultureInfo.InvariantCulture);
                case DateTime date: return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                default: return Convert.ToString(value, CultureInfo.InvariantCulture);
            }
        }
    }

    /// <summary>The figures of the finance dashboard, for one period.</summary>
    public sealed class FinanceOverview
    {
        public decimal Income { get; internal set; }
        public decimal Expenses { get; internal set; }
        public decimal IncomeBefore { get; internal set; }
        public decimal ExpensesBefore { get; internal set; }
        public decimal Balance { get; internal set; }
        public int Pending { get; internal set; }
        public decimal PendingAmount { get; internal set; }
        public int Due { get; internal set; }
        public IReadOnlyList<FinanceSlice> IncomeByCategory { get; internal set; }
        public IReadOnlyList<FinanceSlice> ExpensesByCategory { get; internal set; }
        public IReadOnlyList<FinanceSlice> Accounts { get; internal set; }

        /// <summary>Categories of the year that spent more than their budget.</summary>
        public IReadOnlyList<string> OverBudget { get; internal set; }
    }

    public sealed class FinanceSlice
    {
        public int ID { get; internal set; }
        public string Name { get; internal set; }
        public decimal Amount { get; internal set; }
    }

    /// <summary>
    /// Statements and dashboard figures. Only posted records count. Transfers move money between accounts,
    /// so they are neither income nor expense.
    /// </summary>
    public sealed class FinanceReports
    {
        private readonly FinanceStore store;

        public FinanceReports(string connectionString)
        {
            store = new FinanceStore(connectionString);
        }

        public FinanceOverview Overview(DateTime from, DateTime to, DateTime today)
        {
            var o = new FinanceOverview
            {
                IncomeByCategory = Slices("Income", from, to), ExpensesByCategory = Slices("Expense", from, to),
                Accounts = Slices("SELECT AccountID, Name, OpeningBalance + ISNULL((SELECT SUM(Change) FROM dbo.FinanceLedger l WHERE l.AccountID = a.AccountID), 0) FROM dbo.FinanceAccounts a WHERE IsActive = 1 ORDER BY Name"),
                Due = store.Due(today)
            };
            o.Income = o.IncomeByCategory.Sum(s => s.Amount);
            o.Expenses = o.ExpensesByCategory.Sum(s => s.Amount);
            o.IncomeBefore = Slices("Income", from.AddYears(-1), YearBefore(to)).Sum(s => s.Amount);
            o.ExpensesBefore = Slices("Expense", from.AddYears(-1), YearBefore(to)).Sum(s => s.Amount);
            o.Balance = o.Accounts.Sum(s => s.Amount);
            DataRow pending = store.Table("SELECT COUNT(*), ISNULL(SUM(Amount), 0) FROM dbo.FinanceTransactions WHERE Status = 'Pending'").Rows[0];
            o.Pending = (int)pending[0];
            o.PendingAmount = (decimal)pending[1];
            o.OverBudget = store.Table("SELECT c.Name FROM dbo.FinanceBudgets b JOIN dbo.FinanceYears y ON y.YearID = b.YearID AND @p0 BETWEEN y.StartDate AND y.EndDate JOIN dbo.FinanceCategories c ON c.CategoryID = b.CategoryID AND c.Kind = 'Expense' " +
                "WHERE b.Amount < (SELECT ISNULL(SUM(t.Amount), 0) FROM dbo.FinanceTransactions t WHERE t.CategoryID = b.CategoryID AND t.Status = 'Posted' AND t.Date BETWEEN y.StartDate AND y.EndDate) ORDER BY c.Name", to.Date)
                .Rows.Cast<DataRow>().Select(r => (string)r[0]).ToList();
            return o;
        }

        /// <summary>Income and expenses for each month of a financial year, for the chart.</summary>
        public FinanceFigures Figures(int yearId)
        {
            DataRow year = Year(yearId);
            var figures = new FinanceFigures { Start = (DateTime)year["StartDate"], Name = (string)year["Name"], Years = new int[0] };
            foreach (DataRow r in store.Table("SELECT Kind, DATEDIFF(month, @p0, Date), SUM(Amount) FROM dbo.FinanceTransactions WHERE Status = 'Posted' AND Kind <> 'Transfer' AND Date BETWEEN @p0 AND @p1 GROUP BY Kind, DATEDIFF(month, @p0, Date)", figures.Start, year["EndDate"]).Rows)
            {
                ((string)r[0] == "Income" ? figures.Income : figures.Expenses)[(int)r[1]] = (decimal)r[2];
            }

            return figures;
        }

        private IReadOnlyList<FinanceSlice> Slices(string kind, DateTime from, DateTime to)
        {
            return Slices("SELECT c.CategoryID, c.Name, SUM(t.Amount) FROM dbo.FinanceTransactions t JOIN dbo.FinanceCategories c ON c.CategoryID = t.CategoryID WHERE t.Kind = @p0 AND t.Status = 'Posted' AND t.Date BETWEEN @p1 AND @p2 GROUP BY c.CategoryID, c.Name ORDER BY SUM(t.Amount) DESC, c.Name", kind, from.Date, to.Date);
        }

        private IReadOnlyList<FinanceSlice> Slices(string sql, params object[] values)
        {
            return store.Table(sql, values).Rows.Cast<DataRow>().Select(r => new FinanceSlice { ID = (int)r[0], Name = (string)r[1], Amount = (decimal)r[2] }).ToList();
        }

        /// <summary>The same day a year earlier. The end of February stays the end of February.</summary>
        private static DateTime YearBefore(DateTime day)
        {
            bool monthEnd = day.AddDays(1).Day == 1;
            DateTime before = day.AddYears(-1);
            return monthEnd ? new DateTime(before.Year, before.Month, DateTime.DaysInMonth(before.Year, before.Month)) : before;
        }

        private static string Days(DateTime from, DateTime to) => FinanceReport.Show(from.Date) + " to " + FinanceReport.Show(to.Date);

        /// <summary>Income and expenses by category, next to the same days a year earlier.</summary>
        public FinanceReport IncomeStatement(DateTime from, DateTime to)
        {
            var report = new FinanceReport { Title = "Income and expenditure statement", Subtitle = Days(from, to), Columns = new[] { "Category", "This period", "A year earlier", "Change" } };
            DataTable data = store.Table("SELECT c.Kind, c.Type, c.Name, ISNULL(SUM(CASE WHEN t.Date BETWEEN @p0 AND @p1 THEN t.Amount END), 0), ISNULL(SUM(CASE WHEN t.Date BETWEEN @p2 AND @p3 THEN t.Amount END), 0) " +
                "FROM dbo.FinanceTransactions t JOIN dbo.FinanceCategories c ON c.CategoryID = t.CategoryID WHERE t.Status = 'Posted' AND (t.Date BETWEEN @p0 AND @p1 OR t.Date BETWEEN @p2 AND @p3) GROUP BY c.Kind, c.Type, c.Name ORDER BY c.Name",
                from.Date, to.Date, from.Date.AddYears(-1), YearBefore(to));
            var totals = new decimal[2, 2];
            foreach (string kind in new[] { "Income", "Expense" })
            {
                int k = kind == "Income" ? 0 : 1;
                report.Add(FinanceLine.Heading, k == 0 ? "Income" : "Expenditure");
                foreach (string type in FinanceStore.CategoryTypes)
                {
                    DataRow[] rows = data.Rows.Cast<DataRow>().Where(r => (string)r[0] == kind && (string)r[1] == type).ToArray();
                    foreach (DataRow r in rows)
                    {
                        decimal now = (decimal)r[3], before = (decimal)r[4];
                        report.Add(FinanceLine.Normal, r[2], now, before, now - before);
                        totals[k, 0] += now;
                        totals[k, 1] += before;
                    }
                }

                report.Add(FinanceLine.Total, k == 0 ? "Total income" : "Total expenditure", totals[k, 0], totals[k, 1], totals[k, 0] - totals[k, 1]);
            }

            decimal surplus = totals[0, 0] - totals[1, 0], earlier = totals[0, 1] - totals[1, 1];
            report.Add(FinanceLine.Total, surplus < 0 ? "Deficit" : "Surplus", surplus, earlier, surplus - earlier);
            return report;
        }

        /// <summary>Every month of a financial year next to each other.</summary>
        public FinanceReport MonthlyStatement(int yearId)
        {
            DataRow year = Year(yearId);
            var start = (DateTime)year["StartDate"];
            var report = new FinanceReport
            {
                Title = "Monthly statement", Subtitle = "Financial year " + year["Name"],
                Columns = new[] { "Category" }.Concat(Enumerable.Range(0, 12).Select(m => start.AddMonths(m).ToString("MMM", CultureInfo.InvariantCulture))).Concat(new[] { "Total" }).ToArray()
            };
            var data = store.Table("SELECT c.Kind, c.Name, DATEDIFF(month, @p0, t.Date), SUM(t.Amount) FROM dbo.FinanceTransactions t JOIN dbo.FinanceCategories c ON c.CategoryID = t.CategoryID " +
                "WHERE t.Status = 'Posted' AND t.Date BETWEEN @p0 AND @p1 GROUP BY c.Kind, c.Name, DATEDIFF(month, @p0, t.Date) ORDER BY c.Name", start, year["EndDate"]).Rows.Cast<DataRow>().ToList();
            var surplus = new decimal[13];
            foreach (string kind in new[] { "Income", "Expense" })
            {
                var total = new decimal[13];
                report.Add(FinanceLine.Heading, kind == "Income" ? "Income" : "Expenditure");
                foreach (var category in data.Where(r => (string)r[0] == kind).GroupBy(r => (string)r[1]))
                {
                    var months = new decimal[13];
                    foreach (DataRow r in category) months[(int)r[2]] = (decimal)r[3];
                    months[12] = months.Sum();
                    for (int i = 0; i < 13; i++) total[i] += months[i];
                    report.Add(FinanceLine.Normal, Cells(category.Key, months));
                }

                for (int i = 0; i < 13; i++) surplus[i] += kind == "Income" ? total[i] : -total[i];
                report.Add(FinanceLine.Total, Cells(kind == "Income" ? "Total income" : "Total expenditure", total));
            }

            report.Add(FinanceLine.Total, Cells("Surplus or deficit", surplus));
            return report;
        }

        private static object[] Cells(string name, decimal[] amounts) => new object[] { name }.Concat(amounts.Cast<object>()).ToArray();

        /// <summary>What was in each account, what came in and went out, and what is left.</summary>
        public FinanceReport AccountStatement(DateTime from, DateTime to)
        {
            var report = new FinanceReport { Title = "Cash and bank statement", Subtitle = Days(from, to), Columns = new[] { "Account", "Type", "At the start", "Money in", "Money out", "At the end" } };
            // An account that opened during the period shows its opening balance as the start.
            DataTable data = store.Table("SELECT a.Name, a.Type, CASE WHEN a.OpeningDate <= @p1 THEN a.OpeningBalance ELSE 0 END + ISNULL(SUM(CASE WHEN l.Date < @p0 THEN l.Change END), 0), ISNULL(SUM(CASE WHEN l.Date BETWEEN @p0 AND @p1 AND l.Change > 0 THEN l.Change END), 0), " +
                "ISNULL(-SUM(CASE WHEN l.Date BETWEEN @p0 AND @p1 AND l.Change < 0 THEN l.Change END), 0) FROM dbo.FinanceAccounts a LEFT JOIN dbo.FinanceLedger l ON l.AccountID = a.AccountID GROUP BY a.AccountID, a.Name, a.Type, a.OpeningBalance, a.OpeningDate ORDER BY a.Name", from.Date, to.Date);
            var total = new decimal[4];
            foreach (DataRow r in data.Rows)
            {
                decimal[] v = { (decimal)r[2], (decimal)r[3], (decimal)r[4], 0 };
                v[3] = v[0] + v[1] - v[2];
                for (int i = 0; i < 4; i++) total[i] += v[i];
                report.Add(FinanceLine.Normal, r[0], r[1], v[0], v[1], v[2], v[3]);
            }

            report.Add(FinanceLine.Total, "Total", "", total[0], total[1], total[2], total[3]);
            return report;
        }

        /// <summary>
        /// Budget against actual amounts of a financial year. "Expected so far" is the part of the yearly budget
        /// for the months that have started, in equal parts.
        /// </summary>
        public DataTable Budgets(int yearId, DateTime today)
        {
            DataRow year = Year(yearId);
            var start = (DateTime)year["StartDate"];
            int months = Math.Max(0, Math.Min(12, (today.Year - start.Year) * 12 + today.Month - start.Month + 1));
            DataTable table = store.Table("SELECT c.CategoryID AS ID, c.Kind, c.Name AS Category, b.Amount AS Budget, ROUND(b.Amount * @p2 / 12, 2) AS Expected, " +
                "ISNULL((SELECT SUM(t.Amount) FROM dbo.FinanceTransactions t WHERE t.CategoryID = c.CategoryID AND t.Status = 'Posted' AND t.Date BETWEEN @p0 AND @p1), 0) AS Actual " +
                "FROM dbo.FinanceCategories c LEFT JOIN dbo.FinanceBudgets b ON b.CategoryID = c.CategoryID AND b.YearID = @p3 WHERE c.IsActive = 1 OR b.YearID IS NOT NULL ORDER BY c.Kind DESC, c.Name", start, year["EndDate"], months, yearId);
            table.Columns.Add("Left", typeof(decimal), "Budget - Actual");
            table.Columns.Add("Used", typeof(decimal));
            table.Columns.Add("State", typeof(string));
            foreach (DataRow r in table.Rows)
            {
                if (r.IsNull("Budget")) continue;
                decimal budget = (decimal)r["Budget"], actual = (decimal)r["Actual"], expected = (decimal)r["Expected"];
                if (budget > 0) r["Used"] = Math.Round(100 * actual / budget, 1);
                bool expense = (string)r["Kind"] == "Expense";
                r["State"] = expense ? (actual > budget ? "Over budget" : actual > expected ? "Ahead of plan" : "Within budget") : actual >= expected ? "On target" : "Behind target";
            }

            return table;
        }

        public FinanceReport BudgetReport(int yearId, DateTime today)
        {
            var report = new FinanceReport { Title = "Budget report", Subtitle = "Financial year " + Year(yearId)["Name"] + ", up to " + FinanceReport.Show(today.Date), Columns = new[] { "Category", "Budget", "Expected so far", "Actual", "Left", "Used %", "State" } };
            List<DataRow> rows = Budgets(yearId, today).Rows.Cast<DataRow>().Where(r => !r.IsNull("Budget")).ToList();
            foreach (string kind in new[] { "Income", "Expense" })
            {
                List<DataRow> part = rows.Where(r => (string)r["Kind"] == kind).ToList();
                report.Add(FinanceLine.Heading, kind == "Income" ? "Income" : "Expenditure");
                foreach (DataRow r in part) report.Add(FinanceLine.Normal, r["Category"], r["Budget"], r["Expected"], r["Actual"], r["Left"], r.IsNull("Used") ? null : r["Used"], r["State"]);
                decimal Sum(string column) => part.Sum(r => (decimal)r[column]);
                decimal budget = Sum("Budget");
                report.Add(FinanceLine.Total, kind == "Income" ? "Total income" : "Total expenditure", budget, Sum("Expected"), Sum("Actual"), Sum("Left"), budget > 0 ? Math.Round(100 * Sum("Actual") / budget, 1) : (object)null, "");
            }

            return report;
        }

        /// <summary>Tithes, offerings and donations by giver. Gifts without a name, such as the collection plate, are one line.</summary>
        public FinanceReport Giving(DateTime from, DateTime to)
        {
            var report = new FinanceReport { Title = "Giving report", Subtitle = Days(from, to), Columns = new[] { "Name", "Tithes", "Offerings", "Donations", "Total" } };
            var data = store.Table("SELECT t.MemberID, t.Party, c.Type, t.Amount FROM dbo.FinanceTransactions t JOIN dbo.FinanceCategories c ON c.CategoryID = t.CategoryID WHERE t.Status = 'Posted' AND t.Kind = 'Income' AND c.Type <> 'Other' AND t.Date BETWEEN @p0 AND @p1", from.Date, to.Date).Rows.Cast<DataRow>();
            var total = new decimal[4];
            // Two members can have the same name, so members are told apart by their number.
            foreach (var giver in data.GroupBy(r => new { Member = r[0] as int?, Name = r.IsNull(0) ? (r[1] as string ?? "").ToUpperInvariant() : "" })
                .Select(g => new { g.Key, Name = g.Select(r => r[1] as string).FirstOrDefault(n => n != null) ?? "Without a name", Rows = g.ToList() })
                .OrderBy(g => g.Name == "Without a name").ThenBy(g => g.Name, StringComparer.CurrentCultureIgnoreCase))
            {
                decimal Of(string type) => giver.Rows.Where(r => (string)r[2] == type).Sum(r => (decimal)r[3]);
                decimal[] v = { Of("Tithe"), Of("Offering"), Of("Donation"), 0 };
                v[3] = v[0] + v[1] + v[2];
                for (int i = 0; i < 4; i++) total[i] += v[i];
                report.Add(FinanceLine.Normal, giver.Name, v[0], v[1], v[2], v[3]);
            }

            report.Add(FinanceLine.Total, "Total", total[0], total[1], total[2], total[3]);
            return report;
        }

        /// <summary>The records of a list, with totals of what is posted.</summary>
        public FinanceReport TransactionList(FinanceFilter filter, string subtitle)
        {
            var report = new FinanceReport { Title = "Transactions", Subtitle = subtitle, Columns = new[] { "Number", "Date", "Kind", "Description", "Category", "Name", "Account", "Method", "Status", "Amount" } };
            decimal income = 0, expenses = 0;
            foreach (DataRow r in store.Transactions(filter).Rows)
            {
                report.Add(FinanceLine.Normal, r["Number"], r["Date"], r["Kind"], r["Description"], r["Category"] as string, r["Name"] as string, r["Account"], r["Method"], r["Status"], r["Amount"]);
                if ((string)r["Status"] != "Posted") continue;
                if ((string)r["Kind"] == "Income") income += (decimal)r["Amount"];
                if ((string)r["Kind"] == "Expense") expenses += (decimal)r["Amount"];
            }

            report.Add(FinanceLine.Total, "Total income, posted", null, null, null, null, null, null, null, null, income);
            report.Add(FinanceLine.Total, "Total expenses, posted", null, null, null, null, null, null, null, null, expenses);
            return report;
        }

        private DataRow Year(int id) => store.Table("SELECT Name, StartDate, EndDate FROM dbo.FinanceYears WHERE YearID = @p0", id).Rows[0];
    }
}
