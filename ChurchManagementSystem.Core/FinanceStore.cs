using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace ChurchManagementSystem.Core
{
    public enum FinanceKind { Income, Expense, Transfer }

    /// <summary>The pages of the Finance window.</summary>
    public enum FinanceView { Dashboard, Transactions, Budgets, Recurring, Accounts, Reports, Setup }

    /// <summary>What a person enters for one transaction.</summary>
    public sealed class FinanceEntry
    {
        public FinanceKind Kind { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }

        /// <summary>Not used for transfers.</summary>
        public int? CategoryID { get; set; }
        public int? AccountID { get; set; }

        /// <summary>The receiving account of a transfer.</summary>
        public int? ToAccountID { get; set; }
        public int? MethodID { get; set; }
        public int? MemberID { get; set; }

        /// <summary>Received from, or paid to.</summary>
        public string Party { get; set; }
        public string Reference { get; set; }
        public string Notes { get; set; }
        internal int? RecurringID { get; set; }
        internal int? ReplacesID { get; set; }
    }

    /// <summary>Which transactions to list. Everything left empty is not filtered.</summary>
    public sealed class FinanceFilter
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public FinanceKind? Kind { get; set; }
        public int? CategoryID { get; set; }
        public int? AccountID { get; set; }
        public int? MethodID { get; set; }

        /// <summary>Posted, Pending, Rejected or Void. Empty shows posted and pending records.</summary>
        public string Status { get; set; }
        public decimal? Least { get; set; }
        public decimal? Most { get; set; }

        /// <summary>Looked for in the number, description, name, reference and notes.</summary>
        public string Search { get; set; }
    }

    public sealed class FinanceSettings
    {
        /// <summary>Expenses from this amount need a second person. Null: never.</summary>
        public decimal? ApprovalLimit { get; set; }
        public string ChurchName { get; set; }
        public string ChurchDetails { get; set; }
    }

    /// <summary>
    /// The books of the church. Income, expenses and transfers are in one ledger. Saved records never change:
    /// they are voided with a reason. The database checks the same rules again.
    /// </summary>
    public sealed class FinanceStore
    {
        public static readonly string[] AccountTypes = { "Cash", "Bank", "Mobile money" };
        public static readonly string[] CategoryTypes = { "Tithe", "Offering", "Donation", "Other" };
        public static readonly string[] Frequencies = { "Weekly", "Monthly", "Quarterly", "Yearly" };
        private const decimal LargestAmount = 9999999999999999.99m;
        private const string Names = "CASE t.Kind WHEN 'Transfer' THEN a.Name + N' to ' + ta.Name ELSE a.Name END AS Account";
        private const string Joins = " FROM dbo.FinanceTransactions t JOIN dbo.FinanceAccounts a ON a.AccountID = t.AccountID LEFT JOIN dbo.FinanceAccounts ta ON ta.AccountID = t.ToAccountID" +
            " LEFT JOIN dbo.FinanceCategories c ON c.CategoryID = t.CategoryID JOIN dbo.PaymentMethods m ON m.MethodID = t.MethodID";

        private readonly string _connectionString;

        public FinanceStore(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        #region Amounts

        /// <summary>
        /// Reads an amount typed by the user. Either "." or "," may separate the cents, whatever the
        /// computer's regional settings. Thousands separators are not accepted, because "1,500" is ambiguous.
        /// </summary>
        public static bool TryReadAmount(string text, out decimal amount, out string error)
        {
            error = null;
            string plain = (text ?? "").Trim().Replace(',', '.');
            if (!decimal.TryParse(plain, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount) || amount <= 0)
            {
                error = "Please enter an amount greater than zero, using digits only.";
            }
            // Checked on the typed text: "1,500" would otherwise be read as 1.500 and saved as 1.50.
            else if (plain.IndexOf('.') >= 0 && plain.Length - plain.IndexOf('.') > 3)
            {
                error = "Please use no more than two digits for cents, and do not separate thousands.";
            }
            else if (amount > LargestAmount)
            {
                error = "This amount is too large.";
            }

            return error == null;
        }

        /// <summary>Reads an amount or explains what is wrong with it. A balance may also be zero or negative.</summary>
        public static decimal ReadAmount(string text, bool balance = false)
        {
            string plain = (text ?? "").Trim();
            bool minus = balance && plain.StartsWith("-");
            if (minus) plain = plain.Substring(1);
            if (balance && plain.Trim('0', '.', ',') == "" && plain.IndexOf('0') >= 0) return 0;
            if (!TryReadAmount(plain, out decimal amount, out string error)) throw new UserMessageException(error);
            return minus ? -amount : amount;
        }

        /// <summary>Shows an amount with two decimals, the same way on every computer.</summary>
        public static string Format(decimal amount)
        {
            return amount.ToString("0.00", CultureInfo.InvariantCulture);
        }

        #endregion

        #region Transactions

        /// <summary>Saves records together: all of them or none. Returns their numbers in the database.</summary>
        public int[] Save(params FinanceEntry[] entries)
        {
            if (entries.Length == 0) throw new UserMessageException("There is nothing to save yet.");
            foreach (FinanceEntry entry in entries) Check(entry);
            return InTransaction(run => entries.Select(e => Insert(run, e)).ToArray());
        }

        /// <summary>True when the record will wait for a second person.</summary>
        public bool NeedsApproval(FinanceKind kind, decimal amount)
        {
            decimal? limit = Settings().ApprovalLimit;
            return kind == FinanceKind.Expense && limit.HasValue && amount >= limit;
        }

        private static void Check(FinanceEntry e)
        {
            e.Description = Text(e.Description, 100, "a description");
            if (e.Amount <= 0 || e.Amount > LargestAmount || decimal.Round(e.Amount, 2) != e.Amount) throw new UserMessageException("Please enter an amount greater than zero, with no more than two digits for cents.");
            if (!e.AccountID.HasValue) throw new UserMessageException("Please choose an account.");
            if (!e.MethodID.HasValue) throw new UserMessageException("Please choose a payment method.");
            if (e.Kind == FinanceKind.Transfer)
            {
                e.CategoryID = null;
                if (!e.ToAccountID.HasValue || e.ToAccountID == e.AccountID) throw new UserMessageException("Please choose two different accounts for a transfer.");
            }
            else
            {
                e.ToAccountID = null;
                if (!e.CategoryID.HasValue) throw new UserMessageException("Please choose a category.");
            }

            if (e.Date.Date > DateTime.Today) throw new UserMessageException("The date cannot be in the future.");
            e.Party = Optional(e.Party, 100, "The name");
            e.Reference = Optional(e.Reference, 50, "The reference");
            e.Notes = Optional(e.Notes, 500, "The note");
        }

        private int Insert(Runner run, FinanceEntry e)
        {
            // The highest number stays locked until the end, so numbers have no gaps and no doubles.
            // Number and approval limit are read in the same statement that saves the record.
            return Convert.ToInt32(run.Scalar(
                "DECLARE @seq int = (SELECT ISNULL(MAX(Seq), 0) + 1 FROM dbo.FinanceTransactions WITH (UPDLOCK, HOLDLOCK) WHERE Kind = @p0); " +
                "INSERT INTO dbo.FinanceTransactions (Kind, Seq, Date, Description, Amount, CategoryID, AccountID, ToAccountID, MethodID, MemberID, Party, Reference, Notes, RecurringID, ReplacesID, Status) " +
                "VALUES (@p0, @seq, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12, @p13, " +
                "CASE WHEN @p0 = 'Expense' AND @p3 >= (SELECT ApprovalLimit FROM dbo.FinanceSettings) THEN 'Pending' ELSE 'Posted' END); SELECT SCOPE_IDENTITY();",
                e.Kind.ToString(), e.Date.Date, e.Description, e.Amount, e.CategoryID, e.AccountID, e.ToAccountID, e.MethodID, e.MemberID, e.Party, e.Reference, e.Notes, e.RecurringID, e.ReplacesID));
        }

        /// <summary>Newest first.</summary>
        public DataTable Transactions(FinanceFilter f)
        {
            return Table("SELECT t.TransactionID AS ID, t.Number, t.Date, t.Kind, t.Description, c.Name AS Category, t.Party AS Name, " + Names + ", m.Name AS Method, t.Reference, t.Amount, t.Status" + Joins +
                " WHERE t.Date BETWEEN @p0 AND @p1 AND (@p2 IS NULL OR t.Kind = @p2) AND (@p3 IS NULL OR t.CategoryID = @p3) AND (@p4 IS NULL OR @p4 IN (t.AccountID, t.ToAccountID))" +
                " AND (@p5 IS NULL OR t.MethodID = @p5) AND ((@p6 IS NULL AND t.Status IN ('Posted', 'Pending')) OR t.Status = @p6) AND (@p7 IS NULL OR t.Amount >= @p7) AND (@p8 IS NULL OR t.Amount <= @p8)" +
                " AND (@p9 = '' OR CHARINDEX(@p9, CONCAT(t.Number, N'|', t.Description, N'|', t.Party, N'|', t.Reference, N'|', t.Notes)) > 0) ORDER BY t.Date DESC, t.TransactionID DESC OPTION (RECOMPILE)",
                First(f.From), Last(f.To), f.Kind?.ToString(), f.CategoryID, f.AccountID, f.MethodID, string.IsNullOrEmpty(f.Status) ? null : f.Status, f.Least, f.Most, (f.Search ?? "").Trim());
        }

        /// <summary>Everything about one record, with names.</summary>
        public DataRow Transaction(int id)
        {
            DataTable table = Table("SELECT t.*, c.Name AS Category, c.Type AS CategoryType, " + Names + ", m.Name AS Method, o.Number AS ReplacesNumber, n.Number AS ReplacedByNumber" + Joins +
                " LEFT JOIN dbo.FinanceTransactions o ON o.TransactionID = t.ReplacesID LEFT JOIN dbo.FinanceTransactions n ON n.ReplacesID = t.TransactionID WHERE t.TransactionID = @p0", id);
            if (table.Rows.Count == 0) throw new UserMessageException("This record no longer exists. Refresh the list.");
            return table.Rows[0];
        }

        /// <summary>The values of a record, to start a correction with.</summary>
        public FinanceEntry Entry(int id)
        {
            DataRow r = Transaction(id);
            return new FinanceEntry
            {
                Kind = (FinanceKind)Enum.Parse(typeof(FinanceKind), (string)r["Kind"]), Date = (DateTime)r["Date"], Description = (string)r["Description"], Amount = (decimal)r["Amount"],
                CategoryID = r["CategoryID"] as int?, AccountID = (int)r["AccountID"], ToAccountID = r["ToAccountID"] as int?, MethodID = (int)r["MethodID"], MemberID = r["MemberID"] as int?,
                Party = r["Party"] as string, Reference = r["Reference"] as string, Notes = r["Notes"] as string
            };
        }

        public void Approve(int id)
        {
            One(Execute("UPDATE dbo.FinanceTransactions SET Status = 'Posted', DecidedBy = dbo.AuditUser(), DecidedAt = SYSDATETIME() WHERE TransactionID = @p0 AND Status = 'Pending'", id));
        }

        public void Reject(int id, string reason)
        {
            One(Execute("UPDATE dbo.FinanceTransactions SET Status = 'Rejected', DecidedBy = dbo.AuditUser(), DecidedAt = SYSDATETIME(), Reason = @p1 WHERE TransactionID = @p0 AND Status = 'Pending'", id, Text(reason, 200, "a reason")));
        }

        /// <summary>Takes a record out of the totals. It stays visible, with the reason.</summary>
        public void Void(int id, string reason)
        {
            reason = Text(reason, 200, "a reason");
            InTransaction(run => Void(run, id, reason));
        }

        /// <summary>Voids a record and saves the corrected one, both or neither. Returns the new record.</summary>
        public int Correct(int id, FinanceEntry entry, string reason)
        {
            Check(entry);
            reason = Text(reason, 200, "a reason");
            entry.ReplacesID = id;
            return InTransaction(run =>
            {
                Void(run, id, reason);
                return Insert(run, entry);
            });
        }

        private static int Void(Runner run, int id, string reason)
        {
            return One(run.Execute("UPDATE dbo.FinanceTransactions SET Status = 'Void', VoidedBy = dbo.AuditUser(), VoidedAt = SYSDATETIME(), Reason = @p1 WHERE TransactionID = @p0 AND Status IN ('Pending', 'Posted')", id, reason));
        }

        private static int One(int changed)
        {
            if (changed != 1) throw new UserMessageException("Someone has already dealt with this record. Refresh the list.");
            return changed;
        }

        #endregion

        #region Lists and setup

        /// <summary>ID and Name of the accounts, for choosing one.</summary>
        public DataTable Accounts(bool all = false) => Table("SELECT AccountID AS ID, Name FROM dbo.FinanceAccounts WHERE IsActive = 1 OR @p0 = 1 ORDER BY Name", all ? 1 : 0);

        /// <summary>Every account with its balance, and how much of it was found on statements.</summary>
        public DataTable AccountList()
        {
            return Table("SELECT a.AccountID AS ID, a.Name, a.Type, a.OpeningBalance, a.OpeningDate, a.IsActive, a.OpeningBalance + ISNULL(l.Total, 0) AS Balance, a.OpeningBalance + ISNULL(l.Reconciled, 0) AS Reconciled, ISNULL(l.Waiting, 0) AS [Open], " +
                "(SELECT MAX(StatementDate) FROM dbo.FinanceReconciliations r WHERE r.AccountID = a.AccountID) AS LastStatement, CASE a.IsActive WHEN 1 THEN 'In use' ELSE 'Not in use' END AS State FROM dbo.FinanceAccounts a " +
                "OUTER APPLY (SELECT SUM(x.Change) AS Total, SUM(CASE WHEN i.TransactionID IS NOT NULL THEN x.Change END) AS Reconciled, SUM(CASE WHEN i.TransactionID IS NULL THEN 1 ELSE 0 END) AS Waiting FROM dbo.FinanceLedger x " +
                "LEFT JOIN dbo.FinanceReconciledItems i ON i.TransactionID = x.TransactionID AND i.AccountID = x.AccountID WHERE x.AccountID = a.AccountID) l ORDER BY a.IsActive DESC, a.Name");
        }

        public DataTable Methods(bool all = false) => Table("SELECT MethodID AS ID, Name, IsActive AS [In use] FROM dbo.PaymentMethods WHERE IsActive = 1 OR @p0 = 1 ORDER BY MethodID", all ? 1 : 0);

        public DataTable Categories(FinanceKind? kind, bool all = false)
        {
            return Table("SELECT CategoryID AS ID, Name, Kind, Type, IsActive AS [In use] FROM dbo.FinanceCategories WHERE (Kind = @p0 OR @p0 IS NULL) AND (IsActive = 1 OR @p1 = 1) " +
                "ORDER BY Kind DESC, CASE Type WHEN 'Tithe' THEN 1 WHEN 'Offering' THEN 2 WHEN 'Donation' THEN 3 ELSE 4 END, Name", kind?.ToString(), all ? 1 : 0);
        }

        /// <summary>Members, for choosing a giver.</summary>
        public DataTable Givers() => Table("SELECT MemberID AS ID, LTRIM(RTRIM(Fullname)) AS Name FROM dbo.NewMembers WHERE LTRIM(RTRIM(Fullname)) <> '' ORDER BY Fullname");

        public void SaveCategory(int? id, FinanceKind kind, string type, string name, bool active)
        {
            name = Text(name, 50, "a name for the category");
            if (kind == FinanceKind.Expense) type = "Other";
            Unique(() => id.HasValue
                ? Execute("UPDATE dbo.FinanceCategories SET Name = @p1, Type = @p2, IsActive = @p3 WHERE CategoryID = @p0", id, name, type, active ? 1 : 0)
                : Execute("INSERT INTO dbo.FinanceCategories (Kind, Type, Name, IsActive) VALUES (@p0, @p1, @p2, @p3)", kind.ToString(), type, name, active ? 1 : 0), name);
        }

        public void SaveMethod(int? id, string name, bool active)
        {
            name = Text(name, 40, "a name for the payment method");
            Unique(() => id.HasValue
                ? Execute("UPDATE dbo.PaymentMethods SET Name = @p1, IsActive = @p2 WHERE MethodID = @p0", id, name, active ? 1 : 0)
                : Execute("INSERT INTO dbo.PaymentMethods (Name, IsActive) VALUES (@p0, @p1)", name, active ? 1 : 0), name);
        }

        public void SaveAccount(int? id, string name, string type, decimal opening, DateTime openingDate, bool active)
        {
            name = Text(name, 60, "a name for the account");
            if (id.HasValue)
            {
                if (Count("SELECT COUNT(*) FROM dbo.FinanceTransactions WHERE @p0 IN (AccountID, ToAccountID) AND Date < @p1", id, openingDate.Date) > 0) throw new UserMessageException("There are records in this account before that opening date.");
                if (Count("SELECT COUNT(*) FROM dbo.FinanceAccounts a WHERE AccountID = @p0 AND (OpeningBalance <> @p1 OR OpeningDate <> @p2) AND EXISTS (SELECT 1 FROM dbo.FinanceReconciliations r WHERE r.AccountID = a.AccountID)", id, opening, openingDate.Date) > 0)
                    throw new UserMessageException("This account has been reconciled, so its opening balance and date cannot change.");
                if (!active && AccountBalance(id.Value, null) != 0) throw new UserMessageException("This account still has a balance. Transfer the money before you stop using it.");
            }

            Unique(() => id.HasValue
                ? Execute("UPDATE dbo.FinanceAccounts SET Name = @p1, Type = @p2, OpeningBalance = @p3, OpeningDate = @p4, IsActive = @p5 WHERE AccountID = @p0", id, name, type, opening, openingDate.Date, active ? 1 : 0)
                : Execute("INSERT INTO dbo.FinanceAccounts (Name, Type, OpeningBalance, OpeningDate, IsActive) VALUES (@p0, @p1, @p2, @p3, @p4)", name, type, opening, openingDate.Date, active ? 1 : 0), name);
        }

        public FinanceSettings Settings()
        {
            DataRow r = Table("SELECT ApprovalLimit, ChurchName, ChurchDetails FROM dbo.FinanceSettings").Rows[0];
            return new FinanceSettings { ApprovalLimit = r[0] as decimal?, ChurchName = (string)r[1], ChurchDetails = r[2] as string };
        }

        public void SaveSettings(FinanceSettings s)
        {
            Execute("UPDATE dbo.FinanceSettings SET ApprovalLimit = @p0, ChurchName = @p1, ChurchDetails = @p2", s.ApprovalLimit, Text(s.ChurchName, 100, "the name of the church"), Optional(s.ChurchDetails, 250, "The address"));
            Church.Forget();
        }

        /// <summary>Financial years, newest first.</summary>
        public DataTable Years() => Table("SELECT YearID AS ID, Name, StartDate, EndDate FROM dbo.FinanceYears ORDER BY StartDate DESC");

        public void AddYear(DateTime start)
        {
            if (start.Day != 1) throw new UserMessageException("A financial year starts on the first day of a month.");
            Execute("EXEC dbo.AddFinanceYear @p0", start.Date);
        }

        public DataTable Periods(int yearId)
        {
            return Table("SELECT p.PeriodID AS ID, p.StartDate, p.EndDate, p.IsClosed, p.ClosedBy, p.ClosedAt, (SELECT COUNT(*) FROM dbo.FinanceTransactions t WHERE t.Date BETWEEN p.StartDate AND p.EndDate AND t.Status IN ('Posted', 'Pending')) AS Records " +
                "FROM dbo.FinancePeriods p WHERE p.YearID = @p0 ORDER BY p.StartDate", yearId);
        }

        /// <summary>No record of a closed month can be added, voided or approved.</summary>
        public void SetClosed(int periodId, bool closed)
        {
            Execute("UPDATE dbo.FinancePeriods SET IsClosed = @p1, ClosedBy = CASE @p1 WHEN 1 THEN dbo.AuditUser() END, ClosedAt = CASE @p1 WHEN 1 THEN SYSDATETIME() END WHERE PeriodID = @p0", periodId, closed ? 1 : 0);
        }

        #endregion

        #region Budgets

        /// <summary>Saves the budget of a category for a year. Null removes it.</summary>
        public void SaveBudget(int yearId, int categoryId, decimal? amount)
        {
            if (amount < 0) throw new UserMessageException("A budget cannot be less than zero.");
            InTransaction(run =>
            {
                // Removing needs the right to delete, so an emptied budget is set to zero by others.
                if (!amount.HasValue) return run.Execute("DELETE FROM dbo.FinanceBudgets WHERE YearID = @p0 AND CategoryID = @p1", yearId, categoryId);
                int changed = run.Execute("UPDATE dbo.FinanceBudgets WITH (HOLDLOCK) SET Amount = @p2 WHERE YearID = @p0 AND CategoryID = @p1", yearId, categoryId, amount);
                return changed > 0 ? changed : run.Execute("INSERT INTO dbo.FinanceBudgets (YearID, CategoryID, Amount) VALUES (@p0, @p1, @p2)", yearId, categoryId, amount);
            });
        }

        /// <summary>Copies the budgets of another year, changed by a percentage. Budgets already set are kept.</summary>
        public int CopyBudgets(int fromYear, int toYear, decimal percent)
        {
            return Execute("INSERT INTO dbo.FinanceBudgets (YearID, CategoryID, Amount) SELECT @p1, b.CategoryID, ROUND(b.Amount * (100 + @p2) / 100, 2) FROM dbo.FinanceBudgets b JOIN dbo.FinanceCategories c ON c.CategoryID = b.CategoryID AND c.IsActive = 1 " +
                "WHERE b.YearID = @p0 AND NOT EXISTS (SELECT 1 FROM dbo.FinanceBudgets x WHERE x.YearID = @p1 AND x.CategoryID = b.CategoryID)", fromYear, toYear, percent);
        }

        #endregion

        #region Recurring items

        public DataTable Recurring()
        {
            return Table("SELECT r.RecurringID AS ID, r.Description, r.Kind, r.Amount, c.Name AS Category, a.Name AS Account, m.Name AS Method, r.Party AS Name, r.Frequency, r.NextDate, r.EndDate, r.IsActive " +
                "FROM dbo.FinanceRecurring r JOIN dbo.FinanceCategories c ON c.CategoryID = r.CategoryID JOIN dbo.FinanceAccounts a ON a.AccountID = r.AccountID JOIN dbo.PaymentMethods m ON m.MethodID = r.MethodID ORDER BY r.IsActive DESC, r.NextDate, r.Description");
        }

        /// <summary>The date of the entry is the first time it is due.</summary>
        public void AddRecurring(FinanceEntry e, string frequency, DateTime? end)
        {
            DateTime start = e.Date.Date;
            e.Date = DateTime.Today; // The first date may be in the future; everything else is checked as usual.
            if (e.Kind == FinanceKind.Transfer) throw new UserMessageException("A transfer cannot be repeated.");
            Check(e);
            e.Date = start;
            if (!Frequencies.Contains(frequency)) throw new UserMessageException("Please choose how often it is repeated.");
            if (end < start) throw new UserMessageException("The last date is before the first date.");
            Execute("INSERT INTO dbo.FinanceRecurring (Kind, Description, Amount, CategoryID, AccountID, MethodID, Party, Frequency, StartDate, EndDate, NextDate) VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p8)",
                e.Kind.ToString(), e.Description, e.Amount, e.CategoryID, e.AccountID, e.MethodID, e.Party, frequency, start, end?.Date);
        }

        public void SetRecurring(int id, bool active) => Execute("UPDATE dbo.FinanceRecurring SET IsActive = @p1 WHERE RecurringID = @p0", id, active ? 1 : 0);

        /// <summary>Leaves out the next time, for example when nothing was paid that month.</summary>
        public void SkipRecurring(int id) => InTransaction(run => Advance(run, Recurring(run, id)));

        public int Due(DateTime today) => Count("SELECT COUNT(*) FROM dbo.FinanceRecurring WHERE IsActive = 1 AND NextDate <= @p0 AND (EndDate IS NULL OR NextDate <= EndDate)", today.Date);

        /// <summary>Records everything that is due, also of earlier months. Each item is saved or refused by itself.</summary>
        public int RecordDue(DateTime today, out string problems)
        {
            int saved = 0;
            var failed = new List<string>();
            foreach (DataRow item in Table("SELECT RecurringID, Description FROM dbo.FinanceRecurring WHERE IsActive = 1 AND NextDate <= @p0 AND (EndDate IS NULL OR NextDate <= EndDate) ORDER BY NextDate", today.Date).Rows)
            {
                try
                {
                    saved += InTransaction(run =>
                    {
                        int count = 0;
                        DataRow r = Recurring(run, (int)item[0]);
                        while (true)
                        {
                            var date = (DateTime)r["NextDate"];
                            if (date > today.Date || date > (r["EndDate"] as DateTime? ?? DateTime.MaxValue)) return count;
                            Insert(run, new FinanceEntry
                            {
                                Kind = (FinanceKind)Enum.Parse(typeof(FinanceKind), (string)r["Kind"]), Date = date, Description = (string)r["Description"], Amount = (decimal)r["Amount"], CategoryID = (int)r["CategoryID"],
                                AccountID = (int)r["AccountID"], MethodID = (int)r["MethodID"], Party = r["Party"] as string, RecurringID = (int)r["RecurringID"]
                            });
                            Advance(run, r);
                            count++;
                            r = Recurring(run, (int)item[0]);
                        }
                    });
                }
                catch (SqlException ex) when (IsRule(ex))
                {
                    failed.Add(item[1] + ": " + ex.Errors[0].Message);
                }
            }

            problems = string.Join("\n", failed);
            return saved;
        }

        private static DataRow Recurring(Runner run, int id) => run.Table("SELECT * FROM dbo.FinanceRecurring WITH (UPDLOCK) WHERE RecurringID = @p0", id).Rows[0];

        private static int Advance(Runner run, DataRow r)
        {
            int times = (int)r["TimesRecorded"] + 1;
            return run.Execute("UPDATE dbo.FinanceRecurring SET TimesRecorded = @p1, NextDate = @p2 WHERE RecurringID = @p0", r["RecurringID"], times, DueDate((DateTime)r["StartDate"], (string)r["Frequency"], times));
        }

        /// <summary>Counted from the first date, so an item on the 31st returns to the 31st after a short month.</summary>
        public static DateTime DueDate(DateTime start, string frequency, int times)
        {
            switch (frequency)
            {
                case "Weekly": return start.AddDays(7 * times);
                case "Monthly": return start.AddMonths(times);
                case "Quarterly": return start.AddMonths(3 * times);
                case "Yearly": return start.AddYears(times);
                default: throw new ArgumentOutOfRangeException(nameof(frequency));
            }
        }

        #endregion

        #region Reconciliation

        /// <summary>The balance of an account at the end of a day; null is today and later.</summary>
        public decimal AccountBalance(int accountId, DateTime? at)
        {
            return (decimal)Table("SELECT OpeningBalance + ISNULL((SELECT SUM(Change) FROM dbo.FinanceLedger l WHERE l.AccountID = a.AccountID AND l.Date <= @p1), 0) FROM dbo.FinanceAccounts a WHERE AccountID = @p0", accountId, Last(at)).Rows[0][0];
        }

        /// <summary>The balance made up of the opening balance and everything found on earlier statements.</summary>
        public decimal ReconciledBalance(int accountId)
        {
            return (decimal)Table("SELECT OpeningBalance + ISNULL((SELECT SUM(l.Change) FROM dbo.FinanceLedger l JOIN dbo.FinanceReconciledItems r ON r.TransactionID = l.TransactionID AND r.AccountID = l.AccountID WHERE l.AccountID = a.AccountID), 0) FROM dbo.FinanceAccounts a WHERE AccountID = @p0", accountId).Rows[0][0];
        }

        /// <summary>Records of an account that were not on an earlier statement.</summary>
        public DataTable Unreconciled(int accountId, DateTime upTo)
        {
            return Table("SELECT t.TransactionID AS ID, t.Date, t.Number, t.Description, t.Reference, l.Change AS Amount FROM dbo.FinanceLedger l JOIN dbo.FinanceTransactions t ON t.TransactionID = l.TransactionID " +
                "WHERE l.AccountID = @p0 AND l.Date <= @p1 AND NOT EXISTS (SELECT 1 FROM dbo.FinanceReconciledItems r WHERE r.TransactionID = l.TransactionID AND r.AccountID = l.AccountID) ORDER BY t.Date, t.TransactionID", accountId, upTo.Date);
        }

        public DataTable Reconciliations(int accountId)
        {
            return Table("SELECT r.ReconciliationID AS ID, r.StatementDate, r.StatementBalance, (SELECT COUNT(*) FROM dbo.FinanceReconciledItems i WHERE i.ReconciliationID = r.ReconciliationID) AS Records, r.CompletedBy, r.CompletedAt FROM dbo.FinanceReconciliations r WHERE r.AccountID = @p0 ORDER BY r.StatementDate DESC", accountId);
        }

        /// <summary>Saves which records are on a statement. It must add up exactly.</summary>
        public void Reconcile(int accountId, DateTime date, decimal statementBalance, IReadOnlyCollection<int> transactions)
        {
            if (date.Date > DateTime.Today) throw new UserMessageException("The date of the statement cannot be in the future.");
            InTransaction(run =>
            {
                if ((int)run.Scalar("SELECT COUNT(*) FROM dbo.FinanceReconciliations WITH (UPDLOCK, HOLDLOCK) WHERE AccountID = @p0 AND StatementDate >= @p1", accountId, date.Date) > 0) throw new UserMessageException("There is already a reconciliation for this date or a later one.");
                int id = Convert.ToInt32(run.Scalar("INSERT INTO dbo.FinanceReconciliations (AccountID, StatementDate, StatementBalance) VALUES (@p0, @p1, @p2); SELECT SCOPE_IDENTITY();", accountId, date.Date, statementBalance));
                if (transactions.Count > 0)
                {
                    int found = run.Execute("INSERT INTO dbo.FinanceReconciledItems (TransactionID, AccountID, ReconciliationID) SELECT l.TransactionID, l.AccountID, @p1 FROM dbo.FinanceLedger l " +
                        "JOIN OPENJSON(@p3) j ON CONVERT(int, j.value) = l.TransactionID WHERE l.AccountID = @p0 AND l.Date <= @p2", accountId, id, date.Date, "[" + string.Join(",", transactions) + "]");
                    if (found != transactions.Count) throw new UserMessageException("Some of these records have changed. Open the reconciliation again.");
                }

                var total = (decimal)run.Scalar("SELECT OpeningBalance + ISNULL((SELECT SUM(l.Change) FROM dbo.FinanceLedger l JOIN dbo.FinanceReconciledItems r ON r.TransactionID = l.TransactionID AND r.AccountID = l.AccountID WHERE l.AccountID = a.AccountID), 0) FROM dbo.FinanceAccounts a WHERE AccountID = @p0", accountId);
                if (total != statementBalance) throw new UserMessageException("The ticked records add up to E " + Format(total) + ", but the statement says E " + Format(statementBalance) + ". The difference is E " + Format(statementBalance - total) + ".");
                return id;
            });
        }

        /// <summary>Only the newest reconciliation of an account can be undone.</summary>
        public void UndoReconciliation(int id)
        {
            InTransaction(run =>
            {
                if ((int)run.Scalar("SELECT COUNT(*) FROM dbo.FinanceReconciliations r JOIN dbo.FinanceReconciliations n ON n.AccountID = r.AccountID AND n.StatementDate > r.StatementDate WHERE r.ReconciliationID = @p0", id) > 0) throw new UserMessageException("Undo the newer reconciliations of this account first.");
                run.Execute("DELETE FROM dbo.FinanceReconciledItems WHERE ReconciliationID = @p0", id);
                return One(run.Execute("DELETE FROM dbo.FinanceReconciliations WHERE ReconciliationID = @p0", id));
            });
        }

        #endregion

        #region Database

        internal static DateTime First(DateTime? from) => (from ?? DateTime.MinValue).Date;

        internal static DateTime Last(DateTime? to) => (to ?? DateTime.MaxValue).Date;

        /// <summary>Rules of the database have their own numbers, and a message for the person at the screen.</summary>
        private static bool IsRule(SqlException ex) => ex.Errors[0].Number >= 50100 && ex.Errors[0].Number < 50200;

        private static string Text(string text, int longest, string what)
        {
            text = (text ?? "").Trim();
            if (text == "") throw new UserMessageException("Please enter " + what + ".");
            return Optional(text, longest, "This text");
        }

        private static string Optional(string text, int longest, string what)
        {
            text = (text ?? "").Trim();
            if (text.Length > longest) throw new UserMessageException(what + " can have at most " + longest + " characters.");
            return text == "" ? null : text;
        }

        private static void Unique(Func<int> save, string name)
        {
            try
            {
                save();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new UserMessageException("The name \"" + name + "\" is already used.");
            }
        }

        internal DataTable Table(string sql, params object[] values)
        {
            using (var connection = Open())
            using (var adapter = Db.Adapter(connection, sql, values))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        private int Count(string sql, params object[] values) => (int)Table(sql, values).Rows[0][0];

        private int Execute(string sql, params object[] values)
        {
            using (var connection = Open())
            using (var command = Db.Command(connection, sql, values)) return command.ExecuteNonQuery();
        }

        /// <summary>Runs commands that belong together. An error cancels all of them.</summary>
        private T InTransaction<T>(Func<Runner, T> work)
        {
            using (var connection = Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                T result = work(new Runner(connection, transaction));
                transaction.Commit();
                return result;
            }
        }

        private sealed class Runner
        {
            private readonly SqlConnection connection;
            private readonly SqlTransaction transaction;

            public Runner(SqlConnection connection, SqlTransaction transaction)
            {
                this.connection = connection;
                this.transaction = transaction;
            }

            private T Use<T>(string sql, object[] values, Func<SqlCommand, T> work)
            {
                using (SqlCommand command = Db.Command(connection, sql, values))
                {
                    command.Transaction = transaction;
                    return work(command);
                }
            }

            public int Execute(string sql, params object[] values) => Use(sql, values, c => c.ExecuteNonQuery());

            public object Scalar(string sql, params object[] values) => Use(sql, values, c => c.ExecuteScalar());

            public DataTable Table(string sql, params object[] values)
            {
                return Use(sql, values, c =>
                {
                    var table = new DataTable();
                    using (SqlDataReader reader = c.ExecuteReader()) table.Load(reader);
                    return table;
                });
            }
        }

        private SqlConnection Open()
        {
            var connection = new SqlConnection(_connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        #endregion
    }
}
