using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class ExampleDataTests
    {
        private static readonly string Name = "ChurchExample_" + Guid.NewGuid().ToString("N");
        private static readonly string Folder = Path.Combine(Path.GetTempPath(), Name);
        private static readonly string ConnectionString = On(Name);

        [ClassInitialize]
        public static void Prepare(TestContext context)
        {
            string normal = DatabaseSetup.DataFolder;
            DatabaseSetup.DataFolder = Folder;
            try
            {
                new DatabaseSetup(ConnectionString).Create("Example church", "First person", "Quiet river stone 7", true);
            }
            finally
            {
                DatabaseSetup.DataFolder = normal;
            }
        }

        [ClassCleanup]
        public static void Remove()
        {
            SqlConnection.ClearAllPools();
            Read(On("master"), "ALTER DATABASE [" + Name + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [" + Name + "]; SELECT 1");
            Directory.Delete(Folder, true);
        }

        [TestMethod]
        public void Every_part_of_the_program_has_examples()
        {
            Assert.AreEqual(DatabaseState.Ready, new DatabaseSetup(ConnectionString).State());
            // No screen uses these tables of earlier versions.
            string[] none = Read(ConnectionString, "SELECT t.name FROM sys.tables t JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id < 2 GROUP BY t.name HAVING SUM(p.rows) = 0 ORDER BY t.name").ToArray();
            Assert.AreEqual("Barcodestbl, BorrowedAssets, ChurchAssets, ClassAStudent, ClassBStudent, Credentials, DamagedAssets, JuniorTeacher, KitchenDamagedAssets, Returned_Assets", string.Join(", ", none));
        }

        [TestMethod]
        public void The_books_agree_and_no_account_is_overdrawn()
        {
            Assert.AreEqual("0", Read(ConnectionString, "SELECT COUNT(*) FROM FinanceAccounts a WHERE a.OpeningBalance + (SELECT ISNULL(SUM(Change), 0) FROM FinanceLedger l WHERE l.AccountID = a.AccountID) < 0").Single());
            Assert.AreEqual("2", Read(ConnectionString, "SELECT COUNT(*) FROM FinanceTransactions WHERE Status = 'Pending'").Single());
            Assert.AreEqual("0", Read(ConnectionString, "SELECT COUNT(*) FROM FinanceTransactions WHERE Date > GETDATE()").Single());
        }

        [TestMethod]
        public void People_have_only_made_up_addresses_and_numbers()
        {
            Assert.AreEqual("0", Read(ConnectionString, "SELECT COUNT(*) FROM (SELECT Email FROM NewMembers UNION ALL SELECT Email FROM ChurchStuff UNION ALL SELECT Email FROM ChurchTeacher UNION ALL SELECT Email FROM PreSchoolTeacher) e WHERE Email NOT LIKE '%@example.org'").Single());
            Assert.AreEqual("0", Read(ConnectionString, "SELECT COUNT(*) FROM NewMembers WHERE Mobile NOT LIKE '55501__'").Single());
        }

        [TestMethod]
        public void The_screens_can_read_the_examples()
        {
            Assert.AreEqual(24, new MemberStore(ConnectionString).List("", MemberFilter.Everyone, "").Rows.Count);
            Assert.AreEqual(15, new LearnerStore(ConnectionString).List("", "").Rows.Count);
            RegisterLine[] week = new ClassStore(ConnectionString).Week("A", ClassStore.MondayOf(DateTime.Today).AddDays(-7));
            Assert.AreEqual(8, week.Length);
            Assert.IsTrue(week.All(l => l.Present + l.Absent == 5) && week.Any(l => l.Absent > 0));
            Assert.IsNotNull(new MemberStore(ConnectionString).Get(1).Photo);
        }

        private static string On(string database)
        {
            return new SqlConnectionStringBuilder(TestDatabase.ConnectionString) { InitialCatalog = database, Pooling = false }.ConnectionString;
        }

        private static List<string> Read(string connectionString, string sql)
        {
            var table = new DataTable();
            using (var adapter = new SqlDataAdapter(sql, connectionString)) adapter.Fill(table);
            return table.Rows.Cast<DataRow>().Select(r => Convert.ToString(r[0])).ToList();
        }
    }
}
