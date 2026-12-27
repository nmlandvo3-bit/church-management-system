using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ChurchManagementSystem.Core
{
    /// <summary>Furniture, instruments, kitchen or tools. The two rules differ between categories and are kept in the database.</summary>
    public sealed class AssetCategory
    {
        public int Id { get; internal set; }
        public string Name { get; internal set; }
        public bool MobileRequired { get; internal set; }
        public bool MissingSerialsRequired { get; internal set; }
        public override string ToString() => Name;
    }

    public enum AssetView { Items, Loans, Returns, Damage, History }

    public sealed class AssetLoan
    {
        public int AssetId { get; set; }
        public string BorrowedTo { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string IdNumber { get; set; }
        public string Mobile { get; set; }
        public string Telephone { get; set; }
        public string Address { get; set; }
        public string SerialNumbers { get; set; }
    }

    public sealed class AssetTotals
    {
        public int Available { get; internal set; }
        public int OnLoan { get; internal set; }
        public int Returned { get; internal set; }
        public int Damaged { get; internal set; }
    }

    /// <summary>
    /// Items, stock, loans, returns and damage for every asset category.
    /// Each change and the stock it affects are saved together, or not at all.
    /// </summary>
    public sealed class AssetStore
    {
        public const int LargestQuantity = 1000000;
        private readonly string _connectionString;

        public AssetStore(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public List<AssetCategory> Categories()
        {
            var list = new List<AssetCategory>();
            foreach (DataRow row in Table("SELECT CategoryID, Name, MobileRequired, MissingSerialsRequired FROM dbo.AssetCategories ORDER BY CategoryID").Rows)
            {
                list.Add(new AssetCategory { Id = (int)row[0], Name = (string)row[1], MobileRequired = (bool)row[2], MissingSerialsRequired = (bool)row[3] });
            }

            return list;
        }

        /// <summary>Lists one kind of record. The first column is the record's number. The search looks in every text and date shown.</summary>
        public DataTable List(AssetView view, int categoryId, string search)
        {
            return Table(ListSql(view), categoryId, (search ?? "").Trim());
        }

        private static string ListSql(AssetView view)
        {
            switch (view)
            {
                case AssetView.Items:
                    return @"SELECT a.AssetID AS ID, a.Code, a.Name AS Item, a.Quantity AS Available,
    (SELECT ISNULL(SUM(l.Quantity), 0) FROM dbo.AssetLoans l WHERE l.AssetID = a.AssetID) AS [On loan],
    (SELECT ISNULL(SUM(d.Quantity), 0) FROM dbo.AssetDamage d WHERE d.AssetID = a.AssetID) AS Damaged,
    a.RegisteredDate AS [Registered date]
FROM dbo.Assets a
WHERE a.CategoryID = @p0 AND (@p1 = '' OR CHARINDEX(@p1, CONCAT(a.Code, '|', a.Name, '|', CONVERT(char(10), a.RegisteredDate, 23))) > 0)
ORDER BY a.Code";
                case AssetView.Loans:
                    return @"SELECT x.LoanID AS ID, x.BorrowedTo AS [Borrowed by], a.Code, a.Name AS Item, x.Quantity AS [Still out], x.LoanDate AS Date,
    x.IdNumber AS [ID number], x.Mobile, x.Telephone, x.Address, x.SerialNumbers AS [Serial numbers]
FROM dbo.AssetLoans x JOIN dbo.Assets a ON a.AssetID = x.AssetID
WHERE a.CategoryID = @p0 AND (@p1 = '' OR CHARINDEX(@p1, CONCAT(x.BorrowedTo, '|', a.Code, '|', a.Name, '|', CONVERT(char(10), x.LoanDate, 23), '|', x.Mobile, '|', x.SerialNumbers)) > 0)
ORDER BY x.LoanDate DESC, x.LoanID DESC";
                case AssetView.History:
                    return @"SELECT x.LoanID AS ID, x.BorrowedTo AS [Borrowed by], a.Code, a.Name AS Item, x.Quantity AS [Was out], x.LoanDate AS Date,
    x.IdNumber AS [ID number], x.Mobile, x.Telephone, x.Address, x.SerialNumbers AS [Serial numbers]
FROM dbo.AssetLoanHistory x JOIN dbo.Assets a ON a.AssetID = x.AssetID
WHERE a.CategoryID = @p0 AND (@p1 = '' OR CHARINDEX(@p1, CONCAT(x.BorrowedTo, '|', a.Code, '|', a.Name, '|', CONVERT(char(10), x.LoanDate, 23), '|', x.Mobile, '|', x.SerialNumbers)) > 0)
ORDER BY x.SysEndTime DESC, x.LoanID DESC";
                case AssetView.Returns:
                    return @"SELECT x.ReturnID AS ID, x.ReturnedBy AS [Returned by], a.Code, a.Name AS Item, x.Quantity, x.ReturnDate AS Date, x.MissingSerials AS [Missing serial numbers]
FROM dbo.AssetReturns x JOIN dbo.Assets a ON a.AssetID = x.AssetID
WHERE a.CategoryID = @p0 AND (@p1 = '' OR CHARINDEX(@p1, CONCAT(x.ReturnedBy, '|', a.Code, '|', a.Name, '|', CONVERT(char(10), x.ReturnDate, 23), '|', x.MissingSerials)) > 0)
ORDER BY x.ReturnDate DESC, x.ReturnID DESC";
                case AssetView.Damage:
                    return @"SELECT x.DamageID AS ID, a.Code, a.Name AS Item, x.Quantity, x.DamageDate AS Date, x.DamagedSerials AS [Damaged serial numbers]
FROM dbo.AssetDamage x JOIN dbo.Assets a ON a.AssetID = x.AssetID
WHERE a.CategoryID = @p0 AND (@p1 = '' OR CHARINDEX(@p1, CONCAT(a.Code, '|', a.Name, '|', CONVERT(char(10), x.DamageDate, 23), '|', x.DamagedSerials)) > 0)
ORDER BY x.DamageDate DESC, x.DamageID DESC";
                default: throw new ArgumentOutOfRangeException(nameof(view));
            }
        }

        public AssetTotals Totals(int categoryId)
        {
            DataRow row = Table(@"SELECT
    (SELECT ISNULL(SUM(Quantity), 0) FROM dbo.Assets WHERE CategoryID = @p0),
    (SELECT ISNULL(SUM(x.Quantity), 0) FROM dbo.AssetLoans x JOIN dbo.Assets a ON a.AssetID = x.AssetID WHERE a.CategoryID = @p0),
    (SELECT ISNULL(SUM(x.Quantity), 0) FROM dbo.AssetReturns x JOIN dbo.Assets a ON a.AssetID = x.AssetID WHERE a.CategoryID = @p0),
    (SELECT ISNULL(SUM(x.Quantity), 0) FROM dbo.AssetDamage x JOIN dbo.Assets a ON a.AssetID = x.AssetID WHERE a.CategoryID = @p0)", categoryId).Rows[0];
            return new AssetTotals { Available = (int)row[0], OnLoan = (int)row[1], Returned = (int)row[2], Damaged = (int)row[3] };
        }

        /// <summary>Names of church members, to suggest while a borrower's name is typed.</summary>
        public string[] MemberNames()
        {
            var names = new List<string>();
            foreach (DataRow row in Table("SELECT DISTINCT Fullname FROM dbo.NewMembers WHERE Fullname IS NOT NULL").Rows) names.Add((string)row[0]);
            return names.ToArray();
        }

        /// <summary>The contact details given with this person's latest loan, or null.</summary>
        public AssetLoan LastContact(string borrower)
        {
            DataTable found = Table("SELECT TOP (1) IdNumber, Mobile, Telephone, Address FROM dbo.AssetLoans WHERE BorrowedTo = @p0 ORDER BY LoanID DESC", (borrower ?? "").Trim());
            if (found.Rows.Count == 0) return null;
            DataRow row = found.Rows[0];
            return new AssetLoan { IdNumber = row[0] as string, Mobile = row[1] as string, Telephone = row[2] as string, Address = row[3] as string };
        }

        /// <summary>Adds an item, with or without stock, and returns its new code.</summary>
        public int AddItem(int categoryId, string name, int? quantity, DateTime date)
        {
            name = Need(name, "Please enter the name of the item.");
            if (quantity != null) CheckQuantity(quantity.Value);
            CheckDate(date);
            return Save(run =>
            {
                object next = run.Value("SELECT NextCode FROM dbo.AssetCategories WITH (UPDLOCK, HOLDLOCK) WHERE CategoryID = @p0", categoryId);
                if (next == null) throw new UserMessageException("Please choose a category.");
                if (run.Value("SELECT 1 FROM dbo.Assets WHERE CategoryID = @p0 AND Name = @p1", categoryId, name) != null)
                    throw new UserMessageException("\"" + name + "\" already exists. Please use another name, or add stock to that item.");
                run.Change("INSERT INTO dbo.Assets (CategoryID, Code, Name, Quantity, RegisteredDate) VALUES (@p0, @p1, @p2, @p3, @p4)",
                    categoryId, next, name, quantity, quantity == null ? null : (object)date.Date);
                run.Change("UPDATE dbo.AssetCategories SET NextCode = NextCode + 1 WHERE CategoryID = @p0", categoryId);
                return (int)next;
            });
        }

        public void AddStock(int assetId, int quantity, DateTime date)
        {
            CheckQuantity(quantity);
            CheckDate(date);
            Save(run =>
            {
                int available = LockItem(run, assetId).Available;
                if (available + quantity > LargestQuantity) throw new UserMessageException("The quantity would be too large.");
                return run.Change("UPDATE dbo.Assets SET Quantity = @p1, RegisteredDate = @p2 WHERE AssetID = @p0", assetId, available + quantity, date.Date);
            });
        }

        public void Lend(AssetLoan loan)
        {
            string name = Need(loan.BorrowedTo, "Please enter who borrows it.");
            string address = Need(loan.Address, "Please enter the address.");
            string serials = Need(loan.SerialNumbers, "Please enter the serial numbers.");
            CheckQuantity(loan.Quantity);
            CheckDate(loan.Date);
            Save(run =>
            {
                Item item = LockItem(run, loan.AssetId);
                if (item.MobileRequired) Need(loan.Mobile, "Please enter the mobile number.");
                if (run.Value("SELECT 1 FROM dbo.AssetLoans WHERE AssetID = @p0 AND BorrowedTo = @p1", loan.AssetId, name) != null)
                    throw new UserMessageException(name + " already has a loan record for this item. The same person cannot borrow the same item twice.");
                TakeFromStock(run, loan.AssetId, item, loan.Quantity);
                return run.Change("INSERT INTO dbo.AssetLoans (AssetID, BorrowedTo, Quantity, LoanDate, IdNumber, Mobile, Telephone, Address, SerialNumbers) " +
                    "VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8)",
                    loan.AssetId, name, loan.Quantity, loan.Date.Date, Clean(loan.IdNumber), Clean(loan.Mobile), Clean(loan.Telephone), address, serials);
            });
        }

        /// <summary>Records a full or partial return. The items go back into stock.</summary>
        public void Return(int loanId, int quantity, DateTime date, string missingSerials)
        {
            CheckQuantity(quantity);
            CheckDate(date);
            Save(run =>
            {
                object asset = run.Value("SELECT AssetID FROM dbo.AssetLoans WHERE LoanID = @p0", loanId);
                if (asset == null) throw new UserMessageException("This loan no longer exists.");
                Item item = LockItem(run, (int)asset);
                if (item.MissingSerialsRequired) Need(missingSerials, "Please enter the missing serial numbers, or None.");
                if (run.Change("UPDATE dbo.AssetLoans SET Quantity = Quantity - @p1 WHERE LoanID = @p0 AND Quantity >= @p1", loanId, quantity) != 1)
                    throw new UserMessageException("This is more than the person still has. Nothing was saved.");
                run.Change("INSERT INTO dbo.AssetReturns (AssetID, ReturnedBy, Quantity, ReturnDate, MissingSerials) SELECT AssetID, BorrowedTo, @p1, @p2, @p3 FROM dbo.AssetLoans WHERE LoanID = @p0",
                    loanId, quantity, date.Date, Clean(missingSerials));
                return run.Change("UPDATE dbo.Assets SET Quantity = ISNULL(Quantity, 0) + @p1 WHERE AssetID = @p0", asset, quantity);
            });
        }

        /// <summary>Records damaged items and takes them out of stock.</summary>
        public void RecordDamage(int assetId, int quantity, DateTime date, string damagedSerials)
        {
            string serials = Need(damagedSerials, "Please enter the damaged serial numbers.");
            CheckQuantity(quantity);
            CheckDate(date);
            Save(run =>
            {
                Item item = LockItem(run, assetId);
                // The old screens allowed one damage record per date in each category, so this does too.
                if (run.Value("SELECT 1 FROM dbo.AssetDamage d JOIN dbo.Assets a ON a.AssetID = d.AssetID WHERE a.CategoryID = @p0 AND d.DamageDate = @p1", item.CategoryId, date.Date) != null)
                    throw new UserMessageException("Damage is already recorded for this date in this category. The same date cannot be used twice.");
                TakeFromStock(run, assetId, item, quantity);
                return run.Change("INSERT INTO dbo.AssetDamage (AssetID, Quantity, DamageDate, DamagedSerials) VALUES (@p0, @p1, @p2, @p3)", assetId, quantity, date.Date, serials);
            });
        }

        /// <summary>Removes the stock record but keeps the item and its code. Null removes the stock of the whole category.</summary>
        public void RemoveStock(int categoryId, int? assetId)
        {
            Save(run =>
            {
                // This empties two values instead of deleting a row, so the right to delete is checked here.
                run.Change("EXEC dbo.CheckAccess 'Assets', 3");
                return run.Change("UPDATE dbo.Assets SET Quantity = NULL, RegisteredDate = NULL WHERE CategoryID = @p0 AND Quantity IS NOT NULL AND (@p1 IS NULL OR AssetID = @p1)", categoryId, assetId);
            });
        }

        /// <summary>Deletes an item that has no stock and no records. Otherwise its history would lose its name.</summary>
        public void DeleteItem(int assetId)
        {
            Save(run =>
            {
                if (run.Value("SELECT 1 FROM dbo.Assets a WHERE a.AssetID = @p0 AND (a.Quantity > 0 OR EXISTS (SELECT 1 FROM dbo.AssetLoans x WHERE x.AssetID = a.AssetID) " +
                    "OR EXISTS (SELECT 1 FROM dbo.AssetLoanHistory x WHERE x.AssetID = a.AssetID) OR EXISTS (SELECT 1 FROM dbo.AssetReturns x WHERE x.AssetID = a.AssetID) " +
                    "OR EXISTS (SELECT 1 FROM dbo.AssetDamage x WHERE x.AssetID = a.AssetID))", assetId) != null)
                    throw new UserMessageException("This item still has stock, loans, returns or damage records, so it cannot be deleted.");
                return run.Change("DELETE FROM dbo.Assets WHERE AssetID = @p0", assetId);
            });
        }

        /// <summary>Deletes one loan, return or damage record. Stock does not change, as before.</summary>
        public void Delete(AssetView view, int id)
        {
            Save(run => run.Change(DeleteSql(view, false), id));
        }

        /// <summary>Deletes every loan, return or damage record of a category. Stock does not change, as before.</summary>
        public void DeleteAll(AssetView view, int categoryId)
        {
            Save(run => run.Change(DeleteSql(view, true), categoryId));
        }

        private static string DeleteSql(AssetView view, bool all)
        {
            switch (view)
            {
                case AssetView.Loans:
                    return all ? "DELETE FROM dbo.AssetLoans WHERE AssetID IN (SELECT AssetID FROM dbo.Assets WHERE CategoryID = @p0)" : "DELETE FROM dbo.AssetLoans WHERE LoanID = @p0";
                case AssetView.Returns:
                    return all ? "DELETE FROM dbo.AssetReturns WHERE AssetID IN (SELECT AssetID FROM dbo.Assets WHERE CategoryID = @p0)" : "DELETE FROM dbo.AssetReturns WHERE ReturnID = @p0";
                case AssetView.Damage:
                    return all ? "DELETE FROM dbo.AssetDamage WHERE AssetID IN (SELECT AssetID FROM dbo.Assets WHERE CategoryID = @p0)" : "DELETE FROM dbo.AssetDamage WHERE DamageID = @p0";
                default: throw new ArgumentOutOfRangeException(nameof(view));
            }
        }

        private struct Item
        {
            public int CategoryId;
            public int Available;
            public bool MobileRequired;
            public bool MissingSerialsRequired;
        }

        /// <summary>Reads an item and holds it until the change is saved, so two computers cannot use the same stock.</summary>
        private static Item LockItem(Run run, int assetId)
        {
            DataTable found = run.Rows("SELECT a.CategoryID, ISNULL(a.Quantity, 0), c.MobileRequired, c.MissingSerialsRequired FROM dbo.Assets a WITH (UPDLOCK, HOLDLOCK) " +
                "JOIN dbo.AssetCategories c ON c.CategoryID = a.CategoryID WHERE a.AssetID = @p0", assetId);
            if (found.Rows.Count == 0) throw new UserMessageException("Please choose an item.");
            DataRow row = found.Rows[0];
            return new Item { CategoryId = (int)row[0], Available = (int)row[1], MobileRequired = (bool)row[2], MissingSerialsRequired = (bool)row[3] };
        }

        private static void TakeFromStock(Run run, int assetId, Item item, int quantity)
        {
            if (quantity > item.Available) throw new UserMessageException("Only " + item.Available + " available. Nothing was saved.");
            run.Change("UPDATE dbo.Assets SET Quantity = Quantity - @p1 WHERE AssetID = @p0", assetId, quantity);
        }

        private static string Clean(string text)
        {
            text = (text ?? "").Trim();
            return text == "" ? null : text;
        }

        private static string Need(string text, string message)
        {
            return Clean(text) ?? throw new UserMessageException(message);
        }

        private static void CheckQuantity(int quantity)
        {
            if (quantity < 1 || quantity > LargestQuantity) throw new UserMessageException("Please enter a quantity from 1 to " + LargestQuantity + ".");
        }

        private static void CheckDate(DateTime date)
        {
            if (date.Date > DateTime.Today) throw new UserMessageException("The date cannot be in the future.");
        }

        private DataTable Table(string sql, params object[] values)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var adapter = Db.Adapter(connection, sql, values))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        private T Save<T>(Func<Run, T> work)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    T result = work(new Run(connection, transaction));
                    transaction.Commit();
                    return result;
                }
            }
        }

        /// <summary>Runs statements inside one transaction.</summary>
        private sealed class Run
        {
            private readonly SqlConnection _connection;
            private readonly SqlTransaction _transaction;

            public Run(SqlConnection connection, SqlTransaction transaction)
            {
                _connection = connection;
                _transaction = transaction;
            }

            private SqlCommand Command(string sql, object[] values)
            {
                SqlCommand command = Db.Command(_connection, sql, values);
                command.Transaction = _transaction;
                return command;
            }

            public int Change(string sql, params object[] values)
            {
                using (SqlCommand command = Command(sql, values)) return command.ExecuteNonQuery();
            }

            public object Value(string sql, params object[] values)
            {
                using (SqlCommand command = Command(sql, values)) return command.ExecuteScalar();
            }

            public DataTable Rows(string sql, params object[] values)
            {
                using (SqlCommand command = Command(sql, values))
                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }
    }
}
