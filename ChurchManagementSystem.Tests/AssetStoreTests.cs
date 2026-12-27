using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class AssetStoreTests
    {
        private const int Furniture = 1, Instruments = 2, Kitchen = 3, Tools = 4;
        private static readonly DateTime Day = new DateTime(2026, 12, 5);
        private static int nextDay;
        private readonly AssetStore store = new AssetStore(TestDatabase.As("Asset Manager"));

        [TestMethod]
        public void The_four_categories_keep_their_own_rules()
        {
            CollectionAssert.AreEqual(new[] { "Furniture True True", "Instruments False False", "Kitchen False False", "Tools False False" },
                store.Categories().Select(c => c.Name + " " + c.MobileRequired + " " + c.MissingSerialsRequired).ToArray());

            int chair = Item(Furniture, 5), drum = Item(Instruments, 5);
            Refused("mobile", () => store.Lend(Loan(chair, 1, mobile: "")));
            store.Lend(Loan(drum, 1, mobile: ""));
            store.Lend(Loan(chair, 1));
            Refused("missing serial", () => store.Return(LoanOf(chair), 1, Day, " "));
            store.Return(LoanOf(chair), 1, Day, "None");
            store.Return(LoanOf(drum), 1, Day, "");
        }

        [TestMethod]
        public void Lending_and_returning_in_parts_moves_the_stock()
        {
            foreach (int category in new[] { Furniture, Instruments, Kitchen, Tools })
            {
                int item = Item(category, 10);
                store.Lend(Loan(item, 4, "Ann O'Neil"));
                Assert.AreEqual("6 4", Stock(item));
                store.Return(LoanOf(item), 1, Day, "None");
                store.Return(LoanOf(item), 3, Day.AddDays(1), "7");
                Assert.AreEqual("10 0", Stock(item));
                Refused("more than", () => store.Return(LoanOf(item), 1, Day, "None"));
                Assert.AreEqual("10 0", Stock(item));
                Assert.AreEqual(2, Count("AssetReturns", item));
                Assert.AreEqual(2, Count("AssetLoanHistory", item), "Each earlier state of a loan is kept.");
            }
        }

        [TestMethod]
        public void Nothing_is_saved_when_a_loan_is_refused()
        {
            int item = Item(Tools, 3);
            Refused("Only 3", () => store.Lend(Loan(item, 4)));
            Refused("quantity", () => store.Lend(Loan(item, 0)));
            Refused("quantity", () => store.Lend(Loan(item, -1)));
            Refused("who borrows", () => store.Lend(Loan(item, 1, "  ")));
            Refused("future", () => store.Lend(Loan(item, 1, date: DateTime.Today.AddDays(1))));
            Refused("choose an item", () => store.Lend(Loan(-1, 1)));
            Assert.AreEqual("3 0", Stock(item));

            store.Lend(Loan(item, 1, "Sam"));
            Refused("already has a loan", () => store.Lend(Loan(item, 1, "sam ")));
            Assert.AreEqual("2 1", Stock(item));
        }

        [TestMethod]
        public void Two_computers_cannot_lend_the_same_stock()
        {
            int item = Item(Kitchen, 5);
            int lent = 0;
            Parallel.For(0, 12, i =>
            {
                try
                {
                    new AssetStore(TestDatabase.As("Asset Manager")).Lend(Loan(item, 1, "Person " + i));
                    System.Threading.Interlocked.Increment(ref lent);
                }
                catch (UserMessageException) { }
            });
            Assert.AreEqual(5, lent);
            Assert.AreEqual("0 5", Stock(item));
        }

        [TestMethod]
        public void Damage_leaves_stock_and_uses_a_date_once_per_category()
        {
            DateTime day = FreeDay();
            int pot = Item(Kitchen, 5), pan = Item(Kitchen, 5), saw = Item(Tools, 5);
            store.RecordDamage(pot, 2, day, "3, 4");
            Assert.AreEqual("3 0", Stock(pot));
            Refused("same date", () => store.RecordDamage(pan, 1, day, "1"));
            store.RecordDamage(saw, 1, day, "1");
            Refused("serial", () => store.RecordDamage(pan, 1, FreeDay(), ""));
            Refused("Only 5", () => store.RecordDamage(pan, 6, FreeDay(), "1"));
            Assert.AreEqual("5 0", Stock(pan));
        }

        [TestMethod]
        public void Items_get_a_new_code_and_a_unique_name_in_their_category()
        {
            string name = "Item " + Guid.NewGuid().ToString("N");
            int first = store.AddItem(Tools, name, null, Day);
            Refused("already exists", () => store.AddItem(Tools, " " + name.ToUpperInvariant(), 1, Day));
            store.AddItem(Kitchen, name, 1, Day);
            int id = Id(Tools, name);
            Assert.AreEqual(DBNull.Value, store.List(AssetView.Items, Tools, name).Rows[0]["Available"]);
            store.AddStock(id, 4, Day);
            store.AddStock(id, 2, Day);
            Assert.AreEqual("6 0", Stock(id));
            Refused("cannot be deleted", () => store.DeleteItem(id));
            store.RemoveStock(Tools, id);
            store.DeleteItem(id);
            Assert.IsTrue(store.AddItem(Tools, name, 1, Day) > first, "The code of a deleted item is not used again.");
        }

        [TestMethod]
        public void Items_with_records_cannot_be_deleted()
        {
            int item = Item(Instruments, 1);
            store.Lend(Loan(item, 1));
            Refused("cannot be deleted", () => store.DeleteItem(item));
            store.Delete(AssetView.Loans, LoanOf(item));
            Refused("cannot be deleted", () => store.DeleteItem(item));
        }

        [TestMethod]
        public void Delete_all_touches_only_its_own_category()
        {
            int guitar = Item(Instruments, 5), spoon = Item(Kitchen, 5);
            foreach (int item in new[] { guitar, spoon })
            {
                store.Lend(Loan(item, 2));
                store.Return(LoanOf(item), 1, Day, "None");
                store.RecordDamage(item, 1, FreeDay(), "1");
            }

            foreach (AssetView view in new[] { AssetView.Loans, AssetView.Returns, AssetView.Damage }) store.DeleteAll(view, Instruments);
            store.RemoveStock(Instruments, null);
            AssetTotals gone = store.Totals(Instruments);
            Assert.AreEqual(0, gone.Available + gone.OnLoan + gone.Returned + gone.Damaged);
            Assert.AreEqual("3 1", Stock(spoon));
            Assert.AreEqual(1, Count("AssetReturns", spoon));
            Assert.AreEqual(1, Count("AssetDamage", spoon));
        }

        [TestMethod]
        public void Lists_search_names_codes_and_dates_as_plain_text()
        {
            int item = Item(Furniture, 9);
            store.Lend(Loan(item, 2, "Percy 100%_'; DROP TABLE Assets--"));
            Assert.AreEqual(1, store.List(AssetView.Loans, Furniture, "100%_'; drop").Rows.Count);
            Assert.AreEqual(0, store.List(AssetView.Loans, Furniture, "%_%").Rows.Count);
            Assert.AreEqual(0, store.List(AssetView.Loans, Tools, "Percy").Rows.Count);
            Assert.IsTrue(store.List(AssetView.Loans, Furniture, "2026-12-05").Rows.Count >= 1);
            store.Return(LoanOf(item), 1, Day, "None");
            foreach (AssetView view in Enum.GetValues(typeof(AssetView))) store.List(view, Furniture, "x");
            Assert.AreEqual(1, store.List(AssetView.History, Furniture, "Percy").Rows.Count);
            Assert.AreEqual(1, store.List(AssetView.Returns, Furniture, "Percy").Rows.Count);
            Assert.AreEqual("+2687", store.LastContact("percy 100%_'; drop table assets--").Mobile);
            Assert.IsNull(store.LastContact("Nobody"));
        }

        [TestMethod]
        public void Only_asset_roles_can_change_or_remove_stock()
        {
            int item = Item(Tools, 5);
            store.Lend(Loan(item, 1));
            foreach (string role in new[] { "Teacher", "Church Secretary", "Read-only User" })
            {
                var other = new AssetStore(TestDatabase.As(role));
                foreach (Action action in new Action[]
                {
                    () => other.AddStock(item, 1, Day), () => other.Lend(Loan(item, 1, "X")), () => other.Return(LoanOf(item), 1, Day, "None"),
                    () => other.RemoveStock(Tools, item), () => other.Delete(AssetView.Loans, LoanOf(item)), () => other.AddItem(Tools, "Sneaky", 1, Day)
                })
                    Assert.AreEqual(50100, Assert.ThrowsException<SqlException>(action, role).Errors[0].Number);
            }

            Assert.AreEqual("4 1", Stock(item));
        }

        private int Item(int category, int quantity)
        {
            string name = "Test " + Guid.NewGuid().ToString("N");
            store.AddItem(category, name, quantity, Day);
            return Id(category, name);
        }

        private int Id(int category, string name) => (int)store.List(AssetView.Items, category, name).Rows[0]["ID"];

        private static AssetLoan Loan(int item, int quantity, string name = "Borrower", string mobile = "+2687", DateTime? date = null)
        {
            return new AssetLoan { AssetId = item, Quantity = quantity, BorrowedTo = name, Mobile = mobile, Address = "Test town", SerialNumbers = "1", Date = date ?? Day };
        }

        private static DateTime FreeDay() => new DateTime(2020, 1, 1).AddDays(nextDay++);

        private static int LoanOf(int item) => (int)TestDatabase.Scalar("SELECT MAX(LoanID) FROM dbo.AssetLoans WHERE AssetID = @p0", item);

        private static string Stock(int item) => (string)TestDatabase.Scalar("SELECT CONCAT(Quantity, ' ', (SELECT ISNULL(SUM(Quantity), 0) FROM dbo.AssetLoans WHERE AssetID = @p0)) FROM dbo.Assets WHERE AssetID = @p0", item);

        private static int Count(string table, int item)
        {
            switch (table)
            {
                case "AssetReturns": return (int)TestDatabase.Scalar("SELECT COUNT(*) FROM dbo.AssetReturns WHERE AssetID = @p0", item);
                case "AssetDamage": return (int)TestDatabase.Scalar("SELECT COUNT(*) FROM dbo.AssetDamage WHERE AssetID = @p0", item);
                default: return (int)TestDatabase.Scalar("SELECT COUNT(*) FROM dbo.AssetLoanHistory WHERE AssetID = @p0", item);
            }
        }

        private static void Refused(string part, Action action)
        {
            StringAssert.Contains(Assert.ThrowsException<UserMessageException>(action, part).Message, part);
        }
    }
}
