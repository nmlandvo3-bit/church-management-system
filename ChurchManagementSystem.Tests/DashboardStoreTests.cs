using System;
using System.Linq;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class DashboardStoreTests
    {
        // Other tests add income in 2026 and later, so these figures use years nobody else uses.
        private static readonly DateTime Today = new DateTime(2003, 6, 15);

        private static DashboardData Read(DateTime today, int? year, params Area[] areas)
        {
            return new DashboardStore(TestDatabase.ConnectionString, areas.Contains).Read(today, year);
        }

        [TestMethod]
        public void Only_the_parts_a_person_may_see_are_read()
        {
            DashboardData none = Read(Today, null);
            Assert.IsTrue(none.Members == null && none.Finance == null && none.Services == null && none.Assets == null && none.Staff == null &&
                none.Admissions == null && none.ClassLearners == null);

            DashboardData assets = Read(Today, null, Area.Assets);
            Assert.IsTrue(assets.Assets != null && assets.Finance == null && assets.Members == null);

            DashboardData all = Read(Today, null, (Area[])Enum.GetValues(typeof(Area)));
            Assert.IsTrue(all.Members != null && all.Finance != null && all.Services != null && all.Staff != null && all.Admissions != null && all.ClassLearners != null);
        }

        [TestMethod]
        public void Finance_adds_up_by_month_and_keeps_cents()
        {
            TestDatabase.Scalar("EXEC AddFinanceYear '2001-01-01'; EXEC AddFinanceYear '2002-01-01'; INSERT FinanceAccounts(Name, Type, OpeningDate) VALUES('Dash', 'Cash', '2001-01-01'); INSERT FinanceCategories(Kind, Type, Name) VALUES('Income', 'Other', 'Dash'), ('Expense', 'Other', 'Dash');" +
                "INSERT FinanceTransactions(Kind, Seq, Date, Description, Amount, CategoryID, AccountID, MethodID, Status, Reason) SELECT v.Kind, 900000 + v.N, v.Date, 'D', v.Amount, c.CategoryID, a.AccountID, 1, v.Status, 'x' FROM (VALUES('Income', 1, '2001-01-01', 100.25, 'Posted'), ('Income', 2, '2001-01-31', 50, 'Posted'), " +
                "('Income', 3, '2001-12-31', 10, 'Posted'), ('Income', 4, '2002-01-01', 999, 'Posted'), ('Income', 5, '2001-01-05', 7, 'Void'), ('Expense', 1, '2001-03-05', 200.75, 'Posted')) v(Kind, N, Date, Amount, Status) JOIN FinanceCategories c ON c.Name = 'Dash' AND c.Kind = v.Kind JOIN FinanceAccounts a ON a.Name = 'Dash'");
            FinanceFigures figures = Read(Today, 2001, Area.Finance).Finance;
            Assert.AreEqual(150.25m, figures.Income[0]);
            Assert.AreEqual(10m, figures.Income[11]);
            Assert.AreEqual(200.75m, figures.Expenses[2]);
            Assert.AreEqual(-40.50m, figures.Balance);

            // Without a choice it opens on the newest year with records, and the current year can still be chosen.
            FinanceFigures newest = Read(Today, null, Area.Finance).Finance;
            Assert.AreEqual(2002, newest.Year);
            CollectionAssert.IsSubsetOf(new[] { 2003, 2002, 2001 }, newest.Years.ToArray());
        }

        [TestMethod]
        public void Members_are_counted_by_group_and_joining_year()
        {
            int before = Read(Today, null, Area.Members).Members.Total;
            TestDatabase.Scalar("INSERT NewMembers(Fullname, Stage, Date_of_Joining) VALUES('Dash A', 'Dash group ', '2003/02/01'), ('Dash B', 'dash group', '2003-05-01'), ('Dash C', ' ', '2002/05/01'), ('Dash D', NULL, NULL)");
            MemberFigures members = Read(Today, null, Area.Members).Members;
            Assert.AreEqual(before + 4, members.Total);
            Assert.AreEqual(2, members.JoinedThisYear);
            Assert.AreEqual(2, members.Groups.Single(g => g.Key.Equals("dash group", StringComparison.OrdinalIgnoreCase)).Value);
            Assert.IsTrue(members.Groups.Single(g => g.Key == "Not recorded").Value >= 2);
            Assert.AreEqual(members.Total, members.Groups.Sum(g => g.Value));
        }

        [TestMethod]
        public void Upcoming_services_start_today()
        {
            TestDatabase.Scalar("INSERT AECChurchServices(Service_Name, Preacher, Service_Date, StartTime) VALUES('Past', 'P', '2003-06-14', '09:00'), ('Now', 'P', '2003-06-15', '09:00'), ('Later', NULL, '2003-06-20', NULL)");
            ServiceFigures services = Read(Today, null, Area.Ministries).Services;
            Assert.AreEqual(3, services.ThisYear);
            Assert.AreEqual(new DateTime(2003, 6, 14), services.Last);
            CollectionAssert.AreEqual(new[] { "Now", "Later" }, services.Upcoming.Take(2).Select(s => s.Name).ToArray());
        }
    }
}
