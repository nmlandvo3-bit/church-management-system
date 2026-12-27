-- Made-up finances of last year and this year, up to today, for trying the program. Used by ExampleData.cs.
-- Every person and amount is invented.
SET NOCOUNT, XACT_ABORT ON;
IF EXISTS (SELECT 1 FROM dbo.FinanceTransactions)
    THROW 50000, 'The database already holds records. Nothing was changed.', 1;
BEGIN TRANSACTION;
DECLARE @today date = GETDATE();
DECLARE @last date = DATEFROMPARTS(YEAR(@today) - 1, 1, 1), @this date = DATEFROMPARTS(YEAR(@today), 1, 1);
EXEC dbo.AddFinanceYear @last;

UPDATE dbo.FinanceSettings SET ApprovalLimit = 5000, ChurchDetails = N'Made-up example records';
UPDATE dbo.FinanceAccounts SET Name = N'Main bank account', Type = 'Bank', OpeningBalance = 24500, OpeningDate = @last;
INSERT INTO dbo.FinanceAccounts (Name, Type, OpeningBalance, OpeningDate) VALUES (N'Cash box', 'Cash', 850, @last), (N'Mobile money', 'Mobile money', 1200, @last), (N'Building fund account', 'Bank', 40000, @last);
INSERT INTO dbo.FinanceCategories (Kind, Type, Name) VALUES
    ('Income', 'Tithe', N'Tithes'), ('Income', 'Offering', N'Sunday offering'), ('Income', 'Offering', N'Thanksgiving offering'), ('Income', 'Donation', N'Building fund'), ('Income', 'Donation', N'Mission donations'),
    ('Income', 'Other', N'Hall hire'), ('Income', 'Other', N'Fundraising events'), ('Expense', 'Other', N'Pastor stipend'), ('Expense', 'Other', N'Rent'), ('Expense', 'Other', N'Electricity and water'),
    ('Expense', 'Other', N'Repairs and maintenance'), ('Expense', 'Other', N'Outreach and missions'), ('Expense', 'Other', N'Welfare support'), ('Expense', 'Other', N'Office and printing'),
    ('Expense', 'Other', N'Transport'), ('Expense', 'Other', N'Music and equipment'), ('Expense', 'Other', N'Building project'), ('Expense', 'Other', N'Bank charges');

-- Days, months and Sundays up to today. R is a number from 0 to 99 that looks random but is the same every time.
CREATE TABLE #days (Day date NOT NULL PRIMARY KEY, N int NOT NULL, R int NOT NULL, Growth decimal(5, 2) NOT NULL);
WITH n AS (SELECT TOP (DATEDIFF(day, @last, @today) + 1) ROW_NUMBER() OVER (ORDER BY (SELECT 1)) - 1 AS k FROM sys.all_objects a CROSS JOIN sys.all_objects b)
INSERT INTO #days SELECT DATEADD(day, k, @last), k, (k * 7919 + 37) % 101 % 100, CASE WHEN DATEADD(day, k, @last) >= @this THEN 1.09 ELSE 1 END FROM n;
CREATE TABLE #new (Kind varchar(10) COLLATE DATABASE_DEFAULT, Date date, Description nvarchar(100) COLLATE DATABASE_DEFAULT, Amount decimal(18, 2), Category nvarchar(50) COLLATE DATABASE_DEFAULT, Account nvarchar(60) COLLATE DATABASE_DEFAULT, ToAccount nvarchar(60) COLLATE DATABASE_DEFAULT, Method nvarchar(40) COLLATE DATABASE_DEFAULT, MemberID int, Party nvarchar(100) COLLATE DATABASE_DEFAULT, Reference nvarchar(50) COLLATE DATABASE_DEFAULT);

-- Sundays (1899-12-31 was one) and the deposit on Monday.
INSERT INTO #new SELECT 'Income', Day, N'Sunday offering', ROUND((780 + R * 6.35 + CASE WHEN MONTH(Day) IN (4, 12) THEN 420 ELSE 0 END) * Growth, 1), N'Sunday offering', N'Cash box', NULL, N'Cash', NULL, NULL, NULL
FROM #days WHERE DATEDIFF(day, '18991231', Day) % 7 = 0;
INSERT INTO #new SELECT 'Transfer', DATEADD(day, 1, Date), N'Deposit of the Sunday offering', FLOOR(Amount * 0.8), NULL, N'Cash box', N'Main bank account', N'Cash', NULL, NULL, CONCAT('DEP-', CONVERT(char(8), Date, 112))
FROM #new WHERE DATEADD(day, 1, Date) <= @today;
-- Tithes: each member on a day of their own.
INSERT INTO #new SELECT 'Income', d.Day, N'Tithe', ROUND((160 + m.K * 47 + d.R * 1.5) * d.Growth, 0), N'Tithes', CASE m.K % 3 WHEN 0 THEN N'Mobile money' WHEN 1 THEN N'Main bank account' ELSE N'Cash box' END, NULL,
    CASE m.K % 3 WHEN 0 THEN N'Mobile money' WHEN 1 THEN N'Bank transfer' ELSE N'Cash' END, m.MemberID, m.Fullname, CASE m.K % 3 WHEN 2 THEN NULL ELSE CONCAT('REF', d.N * 100 + m.K) END
FROM #days d JOIN (SELECT TOP (14) MemberID, Fullname, ROW_NUMBER() OVER (ORDER BY MemberID) AS K FROM dbo.NewMembers ORDER BY MemberID) m ON DAY(d.Day) = 2 + m.K * 2 % 26 WHERE (d.R + m.K * 13) % 100 < 88;
INSERT INTO #new SELECT 'Transfer', Day, N'Mobile money to bank', 1500, NULL, N'Mobile money', N'Main bank account', N'Mobile money', NULL, NULL, NULL FROM #days WHERE DAY(Day) = 28;
INSERT INTO #new SELECT 'Transfer', Day, N'Deposit of cash tithes', 2200, NULL, N'Cash box', N'Main bank account', N'Cash', NULL, NULL, CONCAT('DEP-T', N) FROM #days WHERE DAY(Day) = 27;
-- Other income.
INSERT INTO #new SELECT 'Income', Day, N'Thanksgiving service', ROUND((2100 + R * 14) * Growth, 0), N'Thanksgiving offering', N'Main bank account', NULL, N'Bank transfer', NULL, NULL, NULL FROM #days WHERE DAY(Day) = 21 AND MONTH(Day) IN (4, 8, 12);
INSERT INTO #new SELECT 'Income', Day, N'Building fund gift', 900 + R * 25, N'Building fund', N'Building fund account', NULL, N'Bank transfer', NULL, CHOOSE(MONTH(Day) % 4 + 1, N'Example Hardware Store', N'Example Family Trust', N'A friend of the church', N'Example Traders'), CONCAT('BF', N) FROM #days WHERE DAY(Day) = 18;
INSERT INTO #new SELECT 'Income', Day, N'Gift for missions', 350 + R * 8, N'Mission donations', N'Main bank account', NULL, N'Bank transfer', NULL, N'Example Mission Partners', CONCAT('MS', N) FROM #days WHERE DAY(Day) = 11 AND MONTH(Day) % 2 = 1;
INSERT INTO #new SELECT 'Income', Day, N'Hall hire for a function', CHOOSE(R % 3 + 1, 650, 800, 1100), N'Hall hire', N'Main bank account', NULL, N'Bank transfer', NULL, CHOOSE(R % 3 + 1, N'Example Youth Club', N'Example Wedding Planners', N'Example Community Group'), CONCAT('HALL', N) FROM #days WHERE DAY(Day) IN (9, 24) AND R % 100 < 70;
INSERT INTO #new SELECT 'Income', Day, N'Fundraising dinner', 4800 + R * 31, N'Fundraising events', N'Main bank account', NULL, N'Card', NULL, NULL, NULL FROM #days WHERE DAY(Day) = 15 AND MONTH(Day) IN (6, 10);
-- Expenses.
INSERT INTO #new SELECT 'Expense', Day, N'Monthly stipend', 4200 * CASE WHEN Day >= @this THEN 1.05 ELSE 1 END, N'Pastor stipend', N'Main bank account', NULL, N'Bank transfer', NULL, N'Daniel Brooks', NULL FROM #days WHERE DAY(Day) = 25;
INSERT INTO #new SELECT 'Expense', Day, N'Office rent', CASE WHEN Day >= @this THEN 1950 ELSE 1800 END, N'Rent', N'Main bank account', NULL, N'Bank transfer', NULL, N'Example Properties', CONCAT('INV-', CONVERT(char(6), Day, 112)) FROM #days WHERE DAY(Day) = 1;
INSERT INTO #new SELECT 'Expense', Day, N'Electricity and water bill', ROUND((610 + R * 4.27 + CASE WHEN MONTH(Day) IN (6, 7, 8) THEN 260 ELSE 0 END) * Growth, 2), N'Electricity and water', N'Main bank account', NULL, N'Bank transfer', NULL, N'Example Utilities', CONCAT('BILL', N) FROM #days WHERE DAY(Day) = 7;
INSERT INTO #new SELECT 'Expense', Day, CHOOSE(R % 4 + 1, N'Roof repair', N'Paint and brushes', N'Plumbing', N'Door locks'), ROUND(280 + R * 9.4, 2), N'Repairs and maintenance', N'Main bank account', NULL, N'Card', NULL, N'Example Hardware Store', NULL FROM #days WHERE DAY(Day) = 13;
INSERT INTO #new SELECT 'Expense', Day, N'Village outreach', ROUND((700 + R * 8.5) * Growth, 2), N'Outreach and missions', N'Main bank account', NULL, N'Bank transfer', NULL, N'Outreach team', NULL FROM #days WHERE DAY(Day) = 19 AND MONTH(Day) % 2 = 0;
INSERT INTO #new SELECT 'Expense', Day, N'Food parcels', ROUND((390 + R * 3.1) * Growth, 2), N'Welfare support', N'Cash box', NULL, N'Cash', NULL, N'Example Supermarket', CONCAT('TILL', N) FROM #days WHERE DAY(Day) = 16;
INSERT INTO #new SELECT 'Expense', Day, N'Paper and ink', ROUND(120 + R * 1.85, 2), N'Office and printing', N'Cash box', NULL, N'Cash', NULL, N'Example Stationers', NULL FROM #days WHERE DAY(Day) = 5;
INSERT INTO #new SELECT 'Expense', Day, N'Fuel for the minibus', ROUND((95 + R * 1.2) * Growth, 2), N'Transport', N'Cash box', NULL, N'Cash', NULL, N'Example Filling Station', NULL FROM #days WHERE DATEDIFF(day, '18991230', Day) % 7 = 0;
INSERT INTO #new SELECT 'Expense', Day, CHOOSE(MONTH(Day) / 5 + 1, N'Microphones', N'Keyboard', N'Loudspeaker'), 1450 + R * 22, N'Music and equipment', N'Main bank account', NULL, N'Card', NULL, N'Example Music Shop', NULL FROM #days WHERE DAY(Day) = 22 AND MONTH(Day) IN (3, 9);
INSERT INTO #new SELECT 'Expense', Day, N'Building work, part ' + CONVERT(varchar(2), MONTH(Day) / 4), 7200 + R * 45, N'Building project', N'Building fund account', NULL, N'Bank transfer', NULL, N'Example Builders', CONCAT('BW', N) FROM #days WHERE DAY(Day) = 20 AND MONTH(Day) IN (4, 8);
INSERT INTO #new SELECT 'Expense', Day, N'Bank charges', 48.50, N'Bank charges', N'Main bank account', NULL, N'Bank transfer', NULL, N'Bank', NULL FROM #days WHERE DATEADD(day, 1, Day) = DATEADD(month, DATEDIFF(month, 0, Day) + 1, 0);

-- Large expenses of the past were approved by the other person.
INSERT INTO dbo.FinanceTransactions (Kind, Seq, Date, Description, Amount, CategoryID, AccountID, ToAccountID, MethodID, MemberID, Party, Reference, Status, CreatedBy, CreatedAt, DecidedBy, DecidedAt)
SELECT n.Kind, ROW_NUMBER() OVER (PARTITION BY n.Kind ORDER BY n.Date, n.Description, n.Amount, n.Party), n.Date, n.Description, n.Amount, c.CategoryID, a.AccountID, t.AccountID, m.MethodID, n.MemberID, n.Party, n.Reference, 'Posted',
    N'Example treasurer', DATEADD(hour, 15, CONVERT(datetime2(0), n.Date)), CASE WHEN n.Kind = 'Expense' AND n.Amount >= 5000 THEN N'Example approver' END, CASE WHEN n.Kind = 'Expense' AND n.Amount >= 5000 THEN DATEADD(hour, 17, CONVERT(datetime2(0), n.Date)) END
FROM #new n JOIN dbo.FinanceAccounts a ON a.Name = n.Account LEFT JOIN dbo.FinanceAccounts t ON t.Name = n.ToAccount LEFT JOIN dbo.FinanceCategories c ON c.Kind = n.Kind AND c.Name = n.Category JOIN dbo.PaymentMethods m ON m.Name = n.Method;
IF @@ROWCOUNT <> (SELECT COUNT(*) FROM #new) THROW 50000, 'Some example records could not be placed.', 1;

-- One mistake that was voided, one expense that was refused, and two that wait for approval.
DECLARE @seq int = (SELECT MAX(Seq) FROM dbo.FinanceTransactions WHERE Kind = 'Expense'), @bank int = (SELECT AccountID FROM dbo.FinanceAccounts WHERE Name = N'Main bank account');
UPDATE t SET Status = 'Void', VoidedBy = N'Example approver', VoidedAt = SYSDATETIME(), Reason = N'Entered twice' FROM dbo.FinanceTransactions t
WHERE TransactionID = (SELECT TOP 1 TransactionID FROM dbo.FinanceTransactions WHERE Kind = 'Expense' AND Description = N'Paper and ink' AND Date >= @this ORDER BY Date DESC);
INSERT INTO dbo.FinanceTransactions (Kind, Seq, Date, Description, Amount, CategoryID, AccountID, MethodID, Party, Status, CreatedBy, DecidedBy, DecidedAt, Reason)
SELECT 'Expense', @seq + v.N, @today, v.Description, v.Amount, c.CategoryID, @bank, m.MethodID, v.Party, v.Status, N'Example treasurer', v.DecidedBy, CASE WHEN v.DecidedBy IS NOT NULL THEN SYSDATETIME() END, v.Reason
FROM (VALUES (1, N'New sound system', 18500, N'Music and equipment', N'Example Music Shop', 'Rejected', N'Example approver', N'Too expensive this year'), (2, N'Tables and chairs', 7350, N'Repairs and maintenance', N'Example Furniture', 'Pending', NULL, NULL),
    (3, N'Youth camp deposit', 5200, N'Outreach and missions', N'Example Camp Site', 'Pending', NULL, NULL)) v (N, Description, Amount, Category, Party, Status, DecidedBy, Reason)
JOIN dbo.FinanceCategories c ON c.Kind = 'Expense' AND c.Name = v.Category JOIN dbo.PaymentMethods m ON m.Name = N'Bank transfer';

INSERT INTO dbo.FinanceBudgets (YearID, CategoryID, Amount)
SELECT y.YearID, c.CategoryID, ROUND(b.Amount * CASE WHEN y.StartDate = @this THEN 1.08 ELSE 1 END, 0)
FROM (VALUES (N'Tithes', 72000), (N'Sunday offering', 58000), (N'Thanksgiving offering', 8000), (N'Building fund', 25000), (N'Mission donations', 4500), (N'Hall hire', 13000), (N'Fundraising events', 12000), (N'Pastor stipend', 50400), (N'Rent', 21600),
    (N'Electricity and water', 10500), (N'Repairs and maintenance', 8200), (N'Outreach and missions', 7500), (N'Welfare support', 6600), (N'Office and printing', 2600), (N'Transport', 8000), (N'Music and equipment', 5500), (N'Building project', 20000), (N'Bank charges', 600)) b (Name, Amount)
JOIN dbo.FinanceCategories c ON c.Name = b.Name CROSS JOIN dbo.FinanceYears y WHERE y.StartDate IN (@last, @this);

-- Items that come back. The first is due today, so it can be tried.
INSERT INTO dbo.FinanceRecurring (Kind, Description, Amount, CategoryID, AccountID, MethodID, Party, Frequency, StartDate, NextDate)
SELECT v.Kind, v.Description, v.Amount, c.CategoryID, @bank, m.MethodID, v.Party, v.Frequency, v.Start, v.Start
FROM (VALUES ('Expense', N'Internet', 390, N'Office and printing', N'Example Internet', 'Monthly', @today), ('Expense', N'Office rent', 1950, N'Rent', N'Example Properties', 'Monthly', DATEADD(month, DATEDIFF(month, 0, @today) + 1, 0)),
    ('Expense', N'Insurance', 2400, N'Repairs and maintenance', N'Example Insurance', 'Yearly', DATEADD(day, 40, @today)), ('Income', N'Hall hire, Example Youth Club', 650, N'Hall hire', N'Example Youth Club', 'Monthly', DATEADD(day, 6, @today))) v (Kind, Description, Amount, Category, Party, Frequency, Start)
JOIN dbo.FinanceCategories c ON c.Kind = v.Kind AND c.Name = v.Category JOIN dbo.PaymentMethods m ON m.Name = N'Bank transfer';

-- Bank statements up to two months ago agree with the books. Last year is closed.
DECLARE @month date = EOMONTH(@last), @id int;
WHILE @month < DATEADD(month, -2, @today)
BEGIN
    INSERT INTO dbo.FinanceReconciliations (AccountID, StatementDate, StatementBalance, CompletedBy, CompletedAt)
    SELECT @bank, @month, OpeningBalance + (SELECT ISNULL(SUM(Change), 0) FROM dbo.FinanceLedger WHERE AccountID = @bank AND Date <= @month), N'Example treasurer', DATEADD(day, 3, CONVERT(datetime2(0), @month)) FROM dbo.FinanceAccounts WHERE AccountID = @bank;
    SET @id = SCOPE_IDENTITY();
    INSERT INTO dbo.FinanceReconciledItems (TransactionID, AccountID, ReconciliationID)
    SELECT l.TransactionID, l.AccountID, @id FROM dbo.FinanceLedger l WHERE l.AccountID = @bank AND l.Date <= @month AND NOT EXISTS (SELECT 1 FROM dbo.FinanceReconciledItems r WHERE r.TransactionID = l.TransactionID AND r.AccountID = l.AccountID);
    SET @month = EOMONTH(@month, 1);
END;
UPDATE p SET IsClosed = 1, ClosedBy = N'Example approver', ClosedAt = DATEADD(day, 20, CONVERT(datetime2(0), p.EndDate)) FROM dbo.FinancePeriods p WHERE p.StartDate < @this;
COMMIT;
