using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class FinanceStoreTests
    {
        private static readonly DateTime March = new DateTime(2026, 3, 1);
        private static readonly FinanceStore Manager = new FinanceStore(TestDatabase.As("System Administrator")), Officer = new FinanceStore(TestDatabase.As("Finance Officer"));
        private readonly FinanceReports reports = new FinanceReports(TestDatabase.ConnectionString);
        private int cash, bank, tithe, offering, power;

        [TestInitialize]
        public void Start()
        {
            // Maintenance outside the program may clear the books; the program itself never can.
            TestDatabase.Scalar("UPDATE FinancePeriods SET IsClosed = 0; DELETE FROM FinanceReconciledItems; DELETE FROM FinanceReconciliations; UPDATE FinanceSettings SET ApprovalLimit = NULL; DELETE FROM FinanceTransactions; DELETE FROM FinanceRecurring; DELETE FROM FinanceBudgets; DELETE FROM FinanceCategories; DELETE FROM FinanceAccounts;" +
                "INSERT FinanceAccounts(Name, Type, OpeningBalance, OpeningDate) VALUES('Cash box', 'Cash', 100, '2025-01-01'), ('Bank', 'Bank', 1000, '2025-01-01');" +
                "INSERT FinanceCategories(Kind, Type, Name) VALUES('Income', 'Tithe', 'Tithes'), ('Income', 'Offering', 'Sunday offering'), ('Expense', 'Other', 'Power');" +
                "IF NOT EXISTS (SELECT 1 FROM FinanceYears WHERE Name = '2025') EXEC AddFinanceYear '2025-01-01'");
            cash = ID("FinanceAccounts", "AccountID", "Cash box");
            bank = ID("FinanceAccounts", "AccountID", "Bank");
            tithe = ID("FinanceCategories", "CategoryID", "Tithes");
            offering = ID("FinanceCategories", "CategoryID", "Sunday offering");
            power = ID("FinanceCategories", "CategoryID", "Power");
        }

        private static int ID(string table, string column, string name) => (int)TestDatabase.Scalar("SELECT " + column + " FROM " + table + " WHERE Name = @p0", name);

        private FinanceEntry Entry(FinanceKind kind, decimal amount, DateTime date, int? category = null, string party = null)
        {
            return new FinanceEntry
            {
                Kind = kind, Amount = amount, Date = date, Description = "Test " + kind, AccountID = cash, ToAccountID = kind == FinanceKind.Transfer ? bank : (int?)null,
                CategoryID = category ?? (kind == FinanceKind.Income ? tithe : kind == FinanceKind.Expense ? power : (int?)null), MethodID = 1, Party = party
            };
        }

        private static string Refusal(Action action)
        {
            try
            {
                action();
            }
            catch (UserMessageException ex)
            {
                return ex.Message;
            }
            catch (SqlException ex) when (ex.Errors[0].Number >= 50100 && ex.Errors[0].Number < 50200)
            {
                return ex.Errors[0].Message;
            }

            throw new AssertFailedException("Nothing was refused.");
        }

        private static void Refused(string expected, Action action) => StringAssert.Contains(Refusal(action), expected);

        private static object Cell(FinanceReport report, string row, int column) => report.Rows.Single(r => (string)r.Value[0] == row).Value[column];

        [DataTestMethod]
        [DataRow("150", "150.00", "en-GB")]
        [DataRow("150.75", "150.75", "en-GB")]
        [DataRow("150.75", "150.75", "en-ZA")]
        [DataRow("150,75", "150.75", "en-ZA")]
        [DataRow("150,75", "150.75", "en-US")]
        [DataRow(" 0.05 ", "0.05", "en-US")]
        public void Amounts_mean_the_same_under_every_regional_format(string text, string expected, string culture)
        {
            CultureInfo original = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(culture);
                Assert.IsTrue(FinanceStore.TryReadAmount(text, out decimal amount, out string error), error);
                Assert.AreEqual(expected, FinanceStore.Format(amount));
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = original;
            }
        }

        [DataTestMethod]
        [DataRow("150.755")]
        [DataRow("1,500")]
        [DataRow("1.500")]
        [DataRow("12,000")]
        [DataRow("1,500.00")]
        [DataRow("0")]
        [DataRow("-5")]
        [DataRow("")]
        [DataRow("abc")]
        [DataRow("99999999999999999")]
        public void Unclear_or_impossible_amounts_are_refused(string text)
        {
            Assert.IsFalse(FinanceStore.TryReadAmount(text, out _, out string error));
            Assert.IsFalse(string.IsNullOrEmpty(error));
        }

        [TestMethod]
        public void Numbers_have_no_gaps_and_totals_keep_cents()
        {
            int[] ids = Officer.Save(Enumerable.Range(0, 10).Select(i => Entry(FinanceKind.Income, 0.10m, March)).ToArray());
            Refused("choose a category", () => Officer.Save(new FinanceEntry { Kind = FinanceKind.Income, Description = "x", Amount = 1, AccountID = cash, MethodID = 1, Date = March }));
            // The second record breaks a rule of the database, so the first is not saved either, and no number is lost.
            Refused("no financial year", () => Officer.Save(Entry(FinanceKind.Income, 1, March), Entry(FinanceKind.Income, 1, new DateTime(1999, 1, 1))));
            Assert.AreEqual("R00011", Officer.Transaction(Officer.Save(Entry(FinanceKind.Income, 1, March))[0])["Number"]);
            Assert.AreEqual("R00001", Officer.Transaction(ids[0])["Number"]);
            Assert.AreEqual("V00001", Officer.Transaction(Officer.Save(Entry(FinanceKind.Expense, 1, March))[0])["Number"]);
            Assert.AreEqual(102m - 1m, Officer.AccountBalance(cash, null));
            Assert.AreEqual("Finance Officer", Officer.Transaction(ids[0])["CreatedBy"]);
        }

        [TestMethod]
        public void Two_people_saving_at_once_get_different_numbers()
        {
            var threads = Enumerable.Range(0, 4).Select(n => new Thread(() => { for (int i = 0; i < 10; i++) Officer.Save(Entry(FinanceKind.Income, 1, March)); })).ToArray();
            foreach (Thread t in threads) t.Start();
            foreach (Thread t in threads) t.Join();
            Assert.AreEqual("40 40", TestDatabase.Scalar("SELECT CONCAT(COUNT(DISTINCT Seq), ' ', MAX(Seq)) FROM FinanceTransactions"));
        }

        [TestMethod]
        public void Unclear_entries_are_refused()
        {
            FinanceEntry Changed(Action<FinanceEntry> change, FinanceKind kind = FinanceKind.Income)
            {
                FinanceEntry e = Entry(kind, 5, March);
                change(e);
                return e;
            }

            Refused("description", () => Officer.Save(Changed(e => e.Description = " ")));
            Refused("amount", () => Officer.Save(Changed(e => e.Amount = 0)));
            Refused("cents", () => Officer.Save(Changed(e => e.Amount = 1.005m)));
            Refused("future", () => Officer.Save(Changed(e => e.Date = DateTime.Today.AddDays(1))));
            Refused("different accounts", () => Officer.Save(Changed(e => e.ToAccountID = cash, FinanceKind.Transfer)));
            Refused("does not belong", () => Officer.Save(Changed(e => e.CategoryID = power)));
            Refused("opening date", () => Officer.Save(Changed(e => { e.Date = new DateTime(2025, 1, 1); e.AccountID = NewAccount(new DateTime(2026, 1, 1)); })));
            Refused("50 characters", () => Officer.Save(Changed(e => e.Reference = new string('x', 51))));
        }

        private static int NewAccount(DateTime opening)
        {
            Manager.SaveAccount(null, "Account " + Guid.NewGuid().ToString("N").Substring(0, 8), "Bank", 0, opening, true);
            return (int)TestDatabase.Scalar("SELECT MAX(AccountID) FROM FinanceAccounts");
        }

        [TestMethod]
        public void A_transfer_moves_money_but_is_not_income()
        {
            Officer.Save(Entry(FinanceKind.Income, 50, March), Entry(FinanceKind.Transfer, 120, March));
            Assert.AreEqual(30m, Officer.AccountBalance(cash, null));
            Assert.AreEqual(1120m, Officer.AccountBalance(bank, null));
            FinanceOverview o = reports.Overview(March, March.AddDays(30), March);
            Assert.AreEqual(50m, o.Income);
            Assert.AreEqual(0m, o.Expenses);
            Assert.AreEqual(1150m, o.Balance);
        }

        [TestMethod]
        public void Saved_records_are_voided_never_changed_or_deleted()
        {
            int id = Officer.Save(Entry(FinanceKind.Income, 50, March))[0];
            Refused("manages the finances", () => Officer.Void(id, "typing mistake"));
            Refused("a reason", () => Manager.Void(id, " "));
            Refused("never deleted", () => Run(TestDatabase.As("System Administrator"), "DELETE FROM FinanceTransactions"));
            Refused("cannot be changed", () => Run(TestDatabase.As("System Administrator"), "UPDATE FinanceTransactions SET Amount = 5"));
            Refused("cannot be changed", () => Run(TestDatabase.ConnectionString, "UPDATE FinanceTransactions SET Description = 'test income'"));
            int corrected = Manager.Correct(id, Entry(FinanceKind.Income, 55, March), "typing mistake");
            Assert.AreEqual("Void", Officer.Transaction(id)["Status"]);
            Assert.AreEqual("R00002", Officer.Transaction(id)["ReplacedByNumber"]);
            Assert.AreEqual("R00001", Officer.Transaction(corrected)["ReplacesNumber"]);
            Assert.AreEqual(155m, Officer.AccountBalance(cash, null));
            Refused("already dealt with", () => Manager.Void(id, "again"));
            Assert.IsTrue((int)TestDatabase.Scalar("SELECT COUNT(*) FROM AuditLog WHERE TableName = 'FinanceTransactions' AND Username = 'System Administrator' AND NewValues LIKE '%typing mistake%'") > 0);
        }

        private static void Run(string connectionString, string sql)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = Db.Command(connection, sql))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        [TestMethod]
        public void Large_expenses_wait_for_a_second_person()
        {
            Refused("manages the finances", () => Officer.SaveSettings(new FinanceSettings { ChurchName = "x" }));
            Manager.SaveSettings(new FinanceSettings { ApprovalLimit = 500, ChurchName = "Test church" });
            int small = Officer.Save(Entry(FinanceKind.Expense, 499.99m, March))[0], large = Officer.Save(Entry(FinanceKind.Expense, 500, March))[0], other = Officer.Save(Entry(FinanceKind.Expense, 600, March))[0];
            Assert.AreEqual("Posted", Officer.Transaction(small)["Status"]);
            Assert.AreEqual("Pending", Officer.Transaction(large)["Status"]);
            Assert.AreEqual(100m - 499.99m, Officer.AccountBalance(cash, null));
            Refused("second person", () => Run(TestDatabase.As("Finance Officer"), "INSERT FinanceTransactions(Kind, Seq, Date, Description, Amount, CategoryID, AccountID, MethodID, Status) SELECT TOP 1 Kind, 99, Date, Description, Amount, CategoryID, AccountID, MethodID, 'Posted' FROM FinanceTransactions WHERE Status = 'Pending'"));
            Refused("manages the finances", () => Officer.Approve(large));
            Manager.Approve(large);
            Manager.Reject(other, "too expensive");
            Assert.AreEqual("System Administrator", Officer.Transaction(large)["DecidedBy"]);
            Assert.AreEqual(100m - 999.99m, Officer.AccountBalance(cash, null));
            int own = Manager.Save(Entry(FinanceKind.Expense, 700, March))[0];
            Refused("someone else must approve", () => Manager.Approve(own));
            int withdrawn = Officer.Save(Entry(FinanceKind.Expense, 800, March))[0];
            Officer.Void(withdrawn, "not needed");
        }

        [TestMethod]
        public void A_closed_month_does_not_change()
        {
            Manager.SaveSettings(new FinanceSettings { ApprovalLimit = 500, ChurchName = "Test church" });
            int posted = Officer.Save(Entry(FinanceKind.Income, 10, March))[0], pending = Officer.Save(Entry(FinanceKind.Expense, 900, March))[0];
            int period = (int)TestDatabase.Scalar("SELECT PeriodID FROM FinancePeriods WHERE StartDate = @p0", March);
            Refused("manages the finances", () => Officer.SetClosed(period, true));
            Refused("wait for approval", () => Manager.SetClosed(period, true));
            Manager.Reject(pending, "no");
            Manager.SetClosed(period, true);
            Refused("closed", () => Officer.Save(Entry(FinanceKind.Income, 10, March.AddDays(30))));
            Refused("closed", () => Manager.Void(posted, "late"));
            Officer.Save(Entry(FinanceKind.Income, 10, March.AddDays(31)));
            Manager.SetClosed(period, false);
            Manager.Void(posted, "late");
        }

        [TestMethod]
        public void Financial_years_have_twelve_months_and_do_not_overlap()
        {
            Refused("already covers", () => Manager.AddYear(new DateTime(2026, 7, 1)));
            Refused("first day", () => Manager.AddYear(new DateTime(2030, 7, 2)));
            if ((int)TestDatabase.Scalar("SELECT COUNT(*) FROM FinanceYears WHERE StartDate = '2030-07-01'") == 0) Manager.AddYear(new DateTime(2030, 7, 1));
            DataRow year = Officer.Years().Rows[0];
            Assert.AreEqual("2030/2031", year["Name"]);
            DataTable periods = Officer.Periods((int)year["ID"]);
            Assert.AreEqual(12, periods.Rows.Count);
            Assert.AreEqual(new DateTime(2031, 6, 30), periods.Rows[11]["EndDate"]);
        }

        [TestMethod]
        public void Recurring_items_are_recorded_once_for_each_date()
        {
            FinanceEntry rent = Entry(FinanceKind.Expense, 250, new DateTime(2026, 1, 31));
            Officer.AddRecurring(rent, "Monthly", new DateTime(2026, 4, 15));
            Assert.AreEqual(1, Officer.Due(March));
            Assert.AreEqual(2, Officer.RecordDue(March, out string problems));
            Assert.AreEqual("", problems);
            Assert.AreEqual(0, Officer.RecordDue(March, out problems));
            Assert.AreEqual("2026-01-31 2026-02-28", TestDatabase.Scalar("SELECT CONCAT(MIN(Date), ' ', MAX(Date)) FROM FinanceTransactions"));
            Assert.AreEqual(1, Officer.RecordDue(new DateTime(2026, 12, 1), out problems));
            Assert.AreEqual(new DateTime(2026, 4, 30), Officer.Recurring().Rows[0]["NextDate"]);
            Assert.AreEqual(new DateTime(2028, 2, 29), FinanceStore.DueDate(new DateTime(2027, 11, 30), "Quarterly", 1));

            Officer.AddRecurring(Entry(FinanceKind.Income, 5, new DateTime(1990, 1, 1)), "Yearly", null);
            Assert.AreEqual(0, Officer.RecordDue(new DateTime(1990, 6, 1), out problems));
            StringAssert.Contains(problems, "no financial year");
        }

        [TestMethod]
        public void Reconciliation_must_match_the_statement_exactly()
        {
            int[] ids = Officer.Save(Entry(FinanceKind.Income, 50, March), Entry(FinanceKind.Transfer, 20, March), Entry(FinanceKind.Expense, 5.25m, March.AddDays(1)));
            Refused("difference is E -5.25", () => Officer.Reconcile(cash, March.AddDays(5), 124.75m, new[] { ids[0], ids[1] }));
            Assert.AreEqual(3, Officer.Unreconciled(cash, March.AddDays(5)).Rows.Count);
            Officer.Reconcile(cash, March.AddDays(5), 130m, new[] { ids[0], ids[1] });
            Assert.AreEqual(130m, Officer.ReconciledBalance(cash));
            Assert.AreEqual(1, Officer.Unreconciled(cash, March.AddDays(5)).Rows.Count);
            Assert.AreEqual(1, Officer.Unreconciled(bank, March.AddDays(5)).Rows.Count);
            Refused("completed reconciliation", () => Manager.Void(ids[1], "x"));
            Refused("already a reconciliation", () => Officer.Reconcile(cash, March, 130m, new int[0]));
            Refused("Some of these records", () => Officer.Reconcile(cash, March.AddDays(6), 130m, new[] { 0 }));
            DataRow box = Officer.AccountList().Rows.Cast<DataRow>().Single(r => (int)r["ID"] == cash);
            Assert.AreEqual("124.75 130.00 1", string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", box["Balance"], box["Reconciled"], box["Open"]));
            Officer.Reconcile(cash, March.AddDays(9), 124.75m, new[] { ids[2] });
            DataTable done = Officer.Reconciliations(cash);
            Refused("newer", () => Manager.UndoReconciliation((int)done.Rows[1]["ID"]));
            Refused("does not allow", () => Officer.UndoReconciliation((int)done.Rows[0]["ID"]));
            Manager.UndoReconciliation((int)done.Rows[0]["ID"]);
            Manager.UndoReconciliation((int)done.Rows[1]["ID"]);
            Manager.Void(ids[1], "x");
        }

        [TestMethod]
        public void Budgets_compare_with_what_was_spent()
        {
            int year = (int)TestDatabase.Scalar("SELECT YearID FROM FinanceYears WHERE Name = '2026'"), before = (int)TestDatabase.Scalar("SELECT YearID FROM FinanceYears WHERE Name = '2025'");
            Officer.SaveBudget(before, power, 1000);
            Assert.AreEqual(1, Officer.CopyBudgets(before, year, 20));
            Assert.AreEqual(0, Officer.CopyBudgets(before, year, 50));
            Officer.Save(Entry(FinanceKind.Expense, 350, March));
            DataRow r = reports.Budgets(year, March).Rows.Cast<DataRow>().Single(x => (int)x["ID"] == power);
            Assert.AreEqual("1200.00 300.00 350.00 850.00 29.2 Ahead of plan", string.Format(CultureInfo.InvariantCulture, "{0} {1:0.00} {2} {3} {4} {5}", r["Budget"], r["Expected"], r["Actual"], r["Left"], r["Used"], r["State"]));
            Officer.SaveBudget(year, power, 349.99m);
            CollectionAssert.AreEqual(new[] { "Power" }, reports.Overview(March, March, March).OverBudget.ToArray());
            Assert.AreEqual(350m, Cell(reports.BudgetReport(year, March), "Total expenditure", 3));
        }

        [TestMethod]
        public void Statements_agree_with_each_other_and_the_accounts()
        {
            Officer.Save(Entry(FinanceKind.Income, 70, March.AddYears(-1)), Entry(FinanceKind.Income, 200.10m, March, tithe, "Alice Example"), Entry(FinanceKind.Income, 30, March, offering), Entry(FinanceKind.Income, 1.90m, March, offering, "alice example"),
                Entry(FinanceKind.Expense, 300, March.AddDays(40)), Entry(FinanceKind.Transfer, 10, March));
            int voided = Officer.Save(Entry(FinanceKind.Income, 999, March))[0];
            Manager.Void(voided, "test");
            DateTime from = new DateTime(2026, 1, 1), to = new DateTime(2026, 12, 31);
            FinanceReport statement = reports.IncomeStatement(from, to), months = reports.MonthlyStatement((int)TestDatabase.Scalar("SELECT YearID FROM FinanceYears WHERE Name = '2026'")), accounts = reports.AccountStatement(from, to), giving = reports.Giving(from, to);
            Assert.AreEqual(232m, Cell(statement, "Total income", 1));
            Assert.AreEqual(70m, Cell(statement, "Total income", 2));
            Assert.AreEqual(-68m, Cell(statement, "Deficit", 1));
            Assert.AreEqual(-68m, Cell(months, "Surplus or deficit", 13));
            Assert.AreEqual(232m, Cell(months, "Surplus or deficit", 3));
            // Opening balances 1100 + 70 of last year; transfers are in both columns.
            Assert.AreEqual(1170m, Cell(accounts, "Total", 2));
            Assert.AreEqual(1170m - 68m, Cell(accounts, "Total", 5));
            Assert.AreEqual(Officer.AccountBalance(cash, null) + Officer.AccountBalance(bank, null), Cell(accounts, "Total", 5));
            Assert.AreEqual(202m, Cell(giving, "Alice Example", 4));
            Assert.AreEqual(30m, Cell(giving, "Without a name", 2));
            Assert.AreEqual(232m, Cell(giving, "Total", 4));
            Assert.AreEqual(232m, Cell(reports.TransactionList(new FinanceFilter { From = from, To = to }, ""), "Total income, posted", 9));
        }

        [TestMethod]
        public void Transactions_can_be_searched_and_filtered()
        {
            FinanceEntry e = Entry(FinanceKind.Income, 75, March, tithe, "Alice Example");
            e.Reference = "SLIP-100%";
            Officer.Save(e, Entry(FinanceKind.Expense, 20, March.AddDays(1)), Entry(FinanceKind.Transfer, 5, March.AddDays(2)));
            int Rows(FinanceFilter f) => Officer.Transactions(f).Rows.Count;
            Assert.AreEqual(3, Rows(new FinanceFilter()));
            Assert.AreEqual(1, Rows(new FinanceFilter { Search = "slip-100%" }));
            Assert.AreEqual(1, Rows(new FinanceFilter { Search = "r00001" }));
            Assert.AreEqual(1, Rows(new FinanceFilter { AccountID = bank }));
            Assert.AreEqual(2, Rows(new FinanceFilter { Least = 20, Most = 75 }));
            Assert.AreEqual(1, Rows(new FinanceFilter { Kind = FinanceKind.Expense, From = March.AddDays(1), To = March.AddDays(1), CategoryID = power }));
            Assert.AreEqual(0, Rows(new FinanceFilter { Status = "Void" }));
        }

        [TestMethod]
        public void Accounts_and_names_are_protected()
        {
            Refused("already used", () => Officer.SaveCategory(null, FinanceKind.Income, "Other", "tithes", true));
            Officer.SaveCategory(null, FinanceKind.Expense, "Tithe", "Tithes", true);
            Officer.SaveCategory(power, FinanceKind.Expense, "Other", "Electricity", false);
            Assert.AreEqual(1, Officer.Categories(FinanceKind.Expense).Rows.Count);
            Refused("still has a balance", () => Officer.SaveAccount(cash, "Cash box", "Cash", 100, March.AddYears(-1), false));
            Officer.Save(Entry(FinanceKind.Income, 1, March));
            Refused("before that opening date", () => Officer.SaveAccount(cash, "Cash box", "Cash", 100, March.AddDays(1), true));
            Refused("does not allow", () => new FinanceStore(TestDatabase.As("Read-only User")).Save(Entry(FinanceKind.Income, 1, March)));
            Refused("does not allow", () => new FinanceStore(TestDatabase.As("Church Administrator")).Save(Entry(FinanceKind.Income, 1, March)));
        }

        [DataTestMethod]
        [DataRow("0.05", "Zero Emalangeni and five cents")]
        [DataRow("1234.50", "One thousand two hundred and thirty-four Emalangeni and fifty cents")]
        [DataRow("2000000", "Two million Emalangeni only")]
        [DataRow("110019.01", "One hundred and ten thousand nineteen Emalangeni and one cent")]
        public void Amounts_are_written_in_words(string amount, string words)
        {
            Assert.AreEqual(words, AmountInWords.Of(decimal.Parse(amount, CultureInfo.InvariantCulture)));
        }

        [TestMethod]
        public void Balances_may_be_zero_or_negative()
        {
            Assert.AreEqual(-5.5m, FinanceStore.ReadAmount("-5,50", true));
            Assert.AreEqual(0m, FinanceStore.ReadAmount("0.00", true));
            Refused("greater than zero", () => FinanceStore.ReadAmount("0"));
            Refused("greater than zero", () => FinanceStore.ReadAmount("-", true));
            Refused("greater than zero", () => FinanceStore.ReadAmount("", true));
        }

        [TestMethod]
        public void Excel_export_keeps_numbers_and_never_runs_text()
        {
            Officer.Save(Entry(FinanceKind.Income, 1234.5m, March, tithe, "=1+1 <&> \u0001 Ngwane"));
            string path = Path.GetTempFileName();
            try
            {
                XlsxWriter.Write(reports.TransactionList(new FinanceFilter(), "All"), "Church & Co", path);
                using (ZipArchive zip = ZipFile.OpenRead(path))
                using (var reader = new StreamReader(zip.GetEntry("xl/worksheets/sheet1.xml").Open()))
                {
                    var sheet = System.Xml.Linq.XDocument.Parse(reader.ReadToEnd());
                    var cells = sheet.Descendants().Where(x => x.Name.LocalName == "c").ToList();
                    Assert.AreEqual("1234.50", cells.Single(c => (string)c.Attribute("r") == "J6").Value);
                    Assert.AreEqual("=1+1 <&>  Ngwane", cells.Single(c => (string)c.Attribute("r") == "F6").Value);
                    Assert.AreEqual(0, sheet.Descendants().Count(x => x.Name.LocalName == "f"));
                }
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
