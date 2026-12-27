using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace ChurchManagementSystem.Core
{
    /// <summary>The figures on the dashboard. A part is null when the person may not see it.</summary>
    public sealed class DashboardData
    {
        public MemberFigures Members { get; internal set; }
        public FinanceFigures Finance { get; internal set; }
        public ServiceFigures Services { get; internal set; }
        public AssetFigures Assets { get; internal set; }
        public int? Staff { get; internal set; }
        public int? Admissions { get; internal set; }
        public int? ClassLearners { get; internal set; }
    }

    public sealed class MemberFigures
    {
        public int Total { get; internal set; }
        public int JoinedThisYear { get; internal set; }

        /// <summary>Members in each group (Junior, Youth, Mother and so on), largest first.</summary>
        public IReadOnlyList<KeyValuePair<string, int>> Groups { get; internal set; }
    }

    public sealed class FinanceFigures
    {
        public int Year { get; internal set; }

        /// <summary>The first of the twelve months.</summary>
        public System.DateTime Start { get; internal set; }

        /// <summary>What the twelve months are called, such as 2026 or 2026/2027.</summary>
        public string Name { get; internal set; }

        /// <summary>Years with records, and the current year. Newest first.</summary>
        public IReadOnlyList<int> Years { get; internal set; }

        /// <summary>Twelve totals, one for each month.</summary>
        public decimal[] Income { get; } = new decimal[12];
        public decimal[] Expenses { get; } = new decimal[12];
        public decimal TotalIncome => Income.Sum();
        public decimal TotalExpenses => Expenses.Sum();
        public decimal Balance => TotalIncome - TotalExpenses;
    }

    public sealed class ServiceFigures
    {
        public int ThisYear { get; internal set; }
        public DateTime? Last { get; internal set; }
        public IReadOnlyList<ChurchService> Upcoming { get; internal set; }
    }

    public sealed class ChurchService
    {
        public string Name { get; internal set; }
        public string Preacher { get; internal set; }
        public string StartTime { get; internal set; }
        public DateTime Date { get; internal set; }
    }

    public sealed class AssetFigures
    {
        public int Available { get; internal set; }
        public int OnLoan { get; internal set; }
    }

    /// <summary>Reads the dashboard. Only the parts the person may see are read from the database.</summary>
    public sealed class DashboardStore
    {
        private readonly string connectionString;
        private readonly Func<Area, bool> canView;

        public DashboardStore(string connectionString, Func<Area, bool> canView = null)
        {
            this.connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            this.canView = canView ?? (area => Session.Can(area, AccessLevel.View));
        }

        /// <param name="financeYear">Null chooses the newest year with income or expenses.</param>
        public DashboardData Read(DateTime today, int? financeYear = null)
        {
            var data = new DashboardData();
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                if (canView(Area.Members)) data.Members = Members(connection, today);
                if (canView(Area.Finance)) data.Finance = Finance(connection, today, financeYear);
                if (canView(Area.Ministries)) data.Services = Services(connection, today);
                if (canView(Area.Assets)) data.Assets = Assets(connection);
                if (canView(Area.Staff)) data.Staff = Count(connection, "SELECT COUNT(*) FROM ChurchStuff");
                if (canView(Area.PreschoolRecords)) data.Admissions = Count(connection, "SELECT COUNT(*) FROM NewAdmissions");
                if (canView(Area.PreschoolClasses)) data.ClassLearners = Count(connection, "SELECT (SELECT COUNT(*) FROM Schooldays) + (SELECT COUNT(*) FROM SchooldaysA)");
            }

            return data;
        }

        private static MemberFigures Members(SqlConnection connection, DateTime today)
        {
            // The joining date is text: yyyy/mm/dd, yyyy-mm-dd, or as an earlier version of the program saved it, such as Dec  7 2026 12:00AM.
            return new MemberFigures
            {
                Total = Count(connection, "SELECT COUNT(*) FROM NewMembers"),
                JoinedThisYear = Count(connection, "SELECT COUNT(*) FROM NewMembers WHERE LEFT(LTRIM(Date_of_Joining), 4) = @p0 OR LEFT(LTRIM(Date_of_Joining), 11) LIKE '[A-Z][a-z][a-z] % ' + @p0", today.Year.ToString()),
                Groups = List(connection, "SELECT ISNULL(NULLIF(LTRIM(RTRIM(Stage)), ''), 'Not recorded') AS Name, COUNT(*) AS Total FROM NewMembers " +
                    "GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(Stage)), ''), 'Not recorded') ORDER BY Total DESC, Name",
                    row => new KeyValuePair<string, int>(row.GetString(0), row.GetInt32(1)))
            };
        }

        private static FinanceFigures Finance(SqlConnection connection, DateTime today, int? chosen)
        {
            List<int> years = List(connection, "SELECT DISTINCT YEAR(Date) FROM dbo.FinanceTransactions WHERE Status = 'Posted' AND Kind <> 'Transfer'", row => row.GetInt32(0));
            int newest = years.Where(y => y <= today.Year).DefaultIfEmpty(today.Year).Max();
            var figures = new FinanceFigures
            {
                Year = chosen ?? newest,
                Years = years.Union(new[] { today.Year }).OrderByDescending(y => y).ToList()
            };

            const string months = "SELECT MONTH(Date), COALESCE(SUM(Amount), 0) FROM dbo.FinanceTransactions WHERE Kind = @p2 AND Status = 'Posted' AND Date >= @p0 AND Date < @p1 GROUP BY MONTH(Date)";
            DateTime from = figures.Start = new DateTime(figures.Year, 1, 1);
            figures.Name = figures.Year.ToString();
            foreach (var row in List(connection, months, Month, from, from.AddYears(1), "Income")) figures.Income[row.Key - 1] = row.Value;
            foreach (var row in List(connection, months, Month, from, from.AddYears(1), "Expense")) figures.Expenses[row.Key - 1] = row.Value;
            return figures;
        }

        private static KeyValuePair<int, decimal> Month(SqlDataReader row)
        {
            return new KeyValuePair<int, decimal>(row.GetInt32(0), row.GetDecimal(1));
        }

        private static ServiceFigures Services(SqlConnection connection, DateTime today)
        {
            var from = new DateTime(today.Year, 1, 1);
            return new ServiceFigures
            {
                ThisYear = Count(connection, "SELECT COUNT(*) FROM AECChurchServices WHERE Service_Date >= @p0 AND Service_Date < @p1", from, from.AddYears(1)),
                Last = List(connection, "SELECT MAX(Service_Date) FROM AECChurchServices WHERE Service_Date < @p0",
                    row => row.IsDBNull(0) ? (DateTime?)null : row.GetDateTime(0), today.Date).Single(),
                Upcoming = List(connection, "SELECT TOP (5) ISNULL(Service_Name, ''), ISNULL(Preacher, ''), ISNULL(StartTime, ''), Service_Date FROM AECChurchServices " +
                    "WHERE Service_Date >= @p0 ORDER BY Service_Date, ServiceID",
                    row => new ChurchService { Name = row.GetString(0), Preacher = row.GetString(1), StartTime = row.GetString(2), Date = row.GetDateTime(3) }, today.Date)
            };
        }

        private static AssetFigures Assets(SqlConnection connection)
        {
            return new AssetFigures
            {
                Available = Count(connection, "SELECT COALESCE(SUM(Quantity), 0) FROM Assets"),
                OnLoan = Count(connection, "SELECT COALESCE(SUM(Quantity), 0) FROM AssetLoans")
            };
        }

        private static int Count(SqlConnection connection, string sql, params object[] values)
        {
            using (var command = Db.Command(connection, sql, values)) return (int)command.ExecuteScalar();
        }

        private static List<T> List<T>(SqlConnection connection, string sql, Func<SqlDataReader, T> read, params object[] values)
        {
            var rows = new List<T>();
            using (var command = Db.Command(connection, sql, values))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read()) rows.Add(read(reader));
            }

            return rows;
        }
    }
}
