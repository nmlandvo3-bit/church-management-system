# Replaces IncomeTbl, ExpenseTbl and Category with one ledger, and adds accounts, payment methods, financial years,
# budgets, recurring items, reconciliation and approvals. Every old record is compared with its copy before the old tables go.
if ((New-Command 'SELECT (SELECT COUNT(*) FROM dbo.IncomeTbl WHERE Amount <= 0) + (SELECT COUNT(*) FROM dbo.ExpenseTbl WHERE Amount <= 0)').ExecuteScalar()) { throw 'There are income or expense records with an amount of zero or less. Correct them first.' }
if ((New-Command "SELECT (SELECT COUNT(*) FROM dbo.IncomeTbl WHERE CONCAT(Date1, Date2, Surplus) <> '') + (SELECT COUNT(*) FROM dbo.ExpenseTbl WHERE CONCAT(Date1, Date2) <> '')").ExecuteScalar()) { throw 'The unused columns Date1, Date2 or Surplus hold values, which the new tables would not keep.' }
Invoke-Sql @'
CREATE TABLE dbo.FinanceAccounts (
    AccountID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceAccounts PRIMARY KEY,
    Name nvarchar(60) NOT NULL CONSTRAINT UX_FinanceAccounts_Name UNIQUE,
    Type varchar(20) NOT NULL CONSTRAINT CK_FinanceAccounts_Type CHECK (Type IN ('Cash', 'Bank', 'Mobile money')),
    OpeningBalance decimal(18, 2) NOT NULL CONSTRAINT DF_FinanceAccounts_Opening DEFAULT 0,
    OpeningDate date NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_FinanceAccounts_Active DEFAULT 1);
CREATE TABLE dbo.PaymentMethods (
    MethodID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PaymentMethods PRIMARY KEY,
    Name nvarchar(40) NOT NULL CONSTRAINT UX_PaymentMethods_Name UNIQUE,
    IsActive bit NOT NULL CONSTRAINT DF_PaymentMethods_Active DEFAULT 1);
CREATE TABLE dbo.FinanceCategories (
    CategoryID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceCategories PRIMARY KEY,
    Kind varchar(10) NOT NULL CONSTRAINT CK_FinanceCategories_Kind CHECK (Kind IN ('Income', 'Expense')),
    Type varchar(10) NOT NULL,
    Name nvarchar(50) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_FinanceCategories_Active DEFAULT 1,
    CONSTRAINT UX_FinanceCategories_Name UNIQUE (Kind, Name),
    CONSTRAINT CK_FinanceCategories_Type CHECK (Type = 'Other' OR (Kind = 'Income' AND Type IN ('Tithe', 'Offering', 'Donation'))));
CREATE TABLE dbo.FinanceYears (
    YearID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceYears PRIMARY KEY,
    Name nvarchar(20) NOT NULL CONSTRAINT UX_FinanceYears_Name UNIQUE,
    StartDate date NOT NULL CONSTRAINT UX_FinanceYears_Start UNIQUE,
    EndDate date NOT NULL,
    CONSTRAINT CK_FinanceYears_Dates CHECK (DAY(StartDate) = 1 AND EndDate = DATEADD(day, -1, DATEADD(year, 1, StartDate))));
CREATE TABLE dbo.FinancePeriods ( -- The twelve months of a financial year.
    PeriodID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinancePeriods PRIMARY KEY,
    YearID int NOT NULL CONSTRAINT FK_FinancePeriods_Years REFERENCES dbo.FinanceYears (YearID),
    StartDate date NOT NULL CONSTRAINT UX_FinancePeriods_Start UNIQUE,
    EndDate AS EOMONTH(StartDate) PERSISTED,
    IsClosed bit NOT NULL CONSTRAINT DF_FinancePeriods_Closed DEFAULT 0,
    ClosedBy nvarchar(200) NULL,
    ClosedAt datetime2(0) NULL,
    CONSTRAINT CK_FinancePeriods_Start CHECK (DAY(StartDate) = 1));
CREATE TABLE dbo.FinanceTransactions (
    TransactionID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceTransactions PRIMARY KEY,
    Kind varchar(10) NOT NULL CONSTRAINT CK_FinanceTransactions_Kind CHECK (Kind IN ('Income', 'Expense', 'Transfer')),
    Seq int NOT NULL, -- Counts without gaps for each kind.
    Number AS CONVERT(varchar(12), CASE Kind WHEN 'Income' THEN 'R' WHEN 'Expense' THEN 'V' ELSE 'T' END + RIGHT('00000' + CONVERT(varchar(10), Seq), CASE WHEN Seq > 99999 THEN 10 ELSE 5 END)) PERSISTED,
    Date date NOT NULL,
    Description nvarchar(100) NOT NULL,
    Amount decimal(18, 2) NOT NULL CONSTRAINT CK_FinanceTransactions_Amount CHECK (Amount > 0),
    CategoryID int NULL CONSTRAINT FK_FinanceTransactions_Categories REFERENCES dbo.FinanceCategories (CategoryID),
    AccountID int NOT NULL CONSTRAINT FK_FinanceTransactions_Accounts REFERENCES dbo.FinanceAccounts (AccountID),
    ToAccountID int NULL CONSTRAINT FK_FinanceTransactions_ToAccounts REFERENCES dbo.FinanceAccounts (AccountID),
    MethodID int NOT NULL CONSTRAINT FK_FinanceTransactions_Methods REFERENCES dbo.PaymentMethods (MethodID),
    MemberID int NULL, -- The giver, when a member. No foreign key: removing a member must not touch the books.
    Party nvarchar(100) NULL, -- Received from, or paid to. Kept as text for the same reason.
    Reference nvarchar(50) NULL,
    Notes nvarchar(500) NULL,
    Status varchar(10) NOT NULL CONSTRAINT CK_FinanceTransactions_Status CHECK (Status IN ('Pending', 'Posted', 'Rejected', 'Void')),
    CreatedBy nvarchar(200) NOT NULL CONSTRAINT DF_FinanceTransactions_By DEFAULT dbo.AuditUser(),
    CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_FinanceTransactions_At DEFAULT SYSDATETIME(),
    DecidedBy nvarchar(200) NULL, -- Approved or rejected by.
    DecidedAt datetime2(0) NULL,
    VoidedBy nvarchar(200) NULL,
    VoidedAt datetime2(0) NULL,
    Reason nvarchar(200) NULL, -- Why it was rejected or voided.
    RecurringID int NULL,
    ReplacesID int NULL CONSTRAINT FK_FinanceTransactions_Replaces REFERENCES dbo.FinanceTransactions (TransactionID),
    OldRecordID int NULL, -- The number in IncomeTbl or ExpenseTbl.
    CONSTRAINT UX_FinanceTransactions_Seq UNIQUE (Kind, Seq),
    CONSTRAINT CK_FinanceTransactions_Shape CHECK (
        (Kind = 'Transfer' AND CategoryID IS NULL AND ToAccountID IS NOT NULL AND ToAccountID <> AccountID)
        OR (Kind <> 'Transfer' AND CategoryID IS NOT NULL AND ToAccountID IS NULL)),
    CONSTRAINT CK_FinanceTransactions_Reason CHECK (Status NOT IN ('Rejected', 'Void') OR LEN(Reason) > 0));
CREATE INDEX IX_FinanceTransactions_Date ON dbo.FinanceTransactions (Date, Status) INCLUDE (Kind, Amount, CategoryID, AccountID, ToAccountID);
CREATE INDEX IX_FinanceTransactions_Category ON dbo.FinanceTransactions (CategoryID, Date) INCLUDE (Amount, Status);
CREATE INDEX IX_FinanceTransactions_Account ON dbo.FinanceTransactions (AccountID, Date) INCLUDE (Amount, Status, Kind);
CREATE INDEX IX_FinanceTransactions_ToAccount ON dbo.FinanceTransactions (ToAccountID, Date) INCLUDE (Amount, Status) WHERE ToAccountID IS NOT NULL;
CREATE TABLE dbo.FinanceBudgets (
    YearID int NOT NULL CONSTRAINT FK_FinanceBudgets_Years REFERENCES dbo.FinanceYears (YearID),
    CategoryID int NOT NULL CONSTRAINT FK_FinanceBudgets_Categories REFERENCES dbo.FinanceCategories (CategoryID),
    Amount decimal(18, 2) NOT NULL CONSTRAINT CK_FinanceBudgets_Amount CHECK (Amount >= 0),
    CONSTRAINT PK_FinanceBudgets PRIMARY KEY (YearID, CategoryID));
CREATE TABLE dbo.FinanceRecurring (
    RecurringID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceRecurring PRIMARY KEY,
    Kind varchar(10) NOT NULL CONSTRAINT CK_FinanceRecurring_Kind CHECK (Kind IN ('Income', 'Expense')),
    Description nvarchar(100) NOT NULL,
    Amount decimal(18, 2) NOT NULL CONSTRAINT CK_FinanceRecurring_Amount CHECK (Amount > 0),
    CategoryID int NOT NULL CONSTRAINT FK_FinanceRecurring_Categories REFERENCES dbo.FinanceCategories (CategoryID),
    AccountID int NOT NULL CONSTRAINT FK_FinanceRecurring_Accounts REFERENCES dbo.FinanceAccounts (AccountID),
    MethodID int NOT NULL CONSTRAINT FK_FinanceRecurring_Methods REFERENCES dbo.PaymentMethods (MethodID),
    Party nvarchar(100) NULL,
    Frequency varchar(10) NOT NULL CONSTRAINT CK_FinanceRecurring_Frequency CHECK (Frequency IN ('Weekly', 'Monthly', 'Quarterly', 'Yearly')),
    StartDate date NOT NULL,
    EndDate date NULL,
    TimesRecorded int NOT NULL CONSTRAINT DF_FinanceRecurring_Times DEFAULT 0,
    NextDate date NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_FinanceRecurring_Active DEFAULT 1);
ALTER TABLE dbo.FinanceTransactions ADD CONSTRAINT FK_FinanceTransactions_Recurring FOREIGN KEY (RecurringID) REFERENCES dbo.FinanceRecurring (RecurringID);
CREATE UNIQUE INDEX UX_FinanceTransactions_Recurring ON dbo.FinanceTransactions (RecurringID, Date) WHERE RecurringID IS NOT NULL AND ReplacesID IS NULL;
CREATE TABLE dbo.FinanceReconciliations (
    ReconciliationID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceReconciliations PRIMARY KEY,
    AccountID int NOT NULL CONSTRAINT FK_FinanceReconciliations_Accounts REFERENCES dbo.FinanceAccounts (AccountID),
    StatementDate date NOT NULL,
    StatementBalance decimal(18, 2) NOT NULL,
    CompletedBy nvarchar(200) NOT NULL CONSTRAINT DF_FinanceReconciliations_By DEFAULT dbo.AuditUser(),
    CompletedAt datetime2(0) NOT NULL CONSTRAINT DF_FinanceReconciliations_At DEFAULT SYSDATETIME(),
    CONSTRAINT UX_FinanceReconciliations_Date UNIQUE (AccountID, StatementDate));
CREATE TABLE dbo.FinanceReconciledItems ( -- A transfer is on the statements of two accounts.
    TransactionID int NOT NULL CONSTRAINT FK_FinanceReconciledItems_Transactions REFERENCES dbo.FinanceTransactions (TransactionID),
    AccountID int NOT NULL CONSTRAINT FK_FinanceReconciledItems_Accounts REFERENCES dbo.FinanceAccounts (AccountID),
    ReconciliationID int NOT NULL CONSTRAINT FK_FinanceReconciledItems_Reconciliations REFERENCES dbo.FinanceReconciliations (ReconciliationID),
    CONSTRAINT PK_FinanceReconciledItems PRIMARY KEY (TransactionID, AccountID));
CREATE INDEX IX_FinanceReconciledItems_Reconciliation ON dbo.FinanceReconciledItems (ReconciliationID);
CREATE TABLE dbo.FinanceSettings (
    SettingsID int NOT NULL CONSTRAINT PK_FinanceSettings PRIMARY KEY CONSTRAINT CK_FinanceSettings_One CHECK (SettingsID = 1),
    ApprovalLimit decimal(18, 2) NULL CONSTRAINT CK_FinanceSettings_Limit CHECK (ApprovalLimit > 0), -- Expenses from this amount need a second person. Empty: never.
    ChurchName nvarchar(100) NOT NULL,
    ChurchDetails nvarchar(250) NULL);
INSERT INTO dbo.FinanceSettings (SettingsID, ChurchName) VALUES (1, N'Church');
INSERT INTO dbo.PaymentMethods (Name) VALUES (N'Cash'), (N'Bank transfer'), (N'Mobile money'), (N'Cheque'), (N'Card'), (N'Not recorded');
'@
Invoke-Sql @'
CREATE VIEW dbo.FinanceLedger AS -- What each posted transaction does to an account.
SELECT TransactionID, AccountID, Date, Kind, CASE Kind WHEN 'Income' THEN Amount ELSE -Amount END AS Change FROM dbo.FinanceTransactions WHERE Status = 'Posted'
UNION ALL
SELECT TransactionID, ToAccountID, Date, Kind, Amount FROM dbo.FinanceTransactions WHERE Status = 'Posted' AND Kind = 'Transfer';
'@
Invoke-Sql @'
CREATE PROCEDURE dbo.AddFinanceYear @Start date AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.FinanceYears WHERE StartDate <= DATEADD(day, -1, DATEADD(year, 1, @Start)) AND EndDate >= @Start)
        THROW 50111, 'A financial year already covers some of these months.', 1;
    INSERT INTO dbo.FinanceYears (Name, StartDate, EndDate)
    VALUES (CONVERT(varchar(4), YEAR(@Start)) + CASE WHEN MONTH(@Start) = 1 THEN '' ELSE '/' + CONVERT(varchar(4), YEAR(@Start) + 1) END, @Start, DATEADD(day, -1, DATEADD(year, 1, @Start)));
    DECLARE @year int = SCOPE_IDENTITY();
    INSERT INTO dbo.FinancePeriods (YearID, StartDate)
    SELECT @year, DATEADD(month, n, @Start) FROM (VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9), (10), (11)) m (n);
END;
'@
Invoke-Sql @'
-- One year for every calendar year with records, and the current one.
DECLARE @year int;
DECLARE years CURSOR LOCAL STATIC FOR
    SELECT YEAR(Date) FROM dbo.IncomeTbl UNION SELECT YEAR(Date) FROM dbo.ExpenseTbl UNION SELECT YEAR(GETDATE()) ORDER BY 1;
OPEN years;
FETCH NEXT FROM years INTO @year;
WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @start date = DATEFROMPARTS(@year, 1, 1);
    EXEC dbo.AddFinanceYear @start;
    FETCH NEXT FROM years INTO @year;
END;
-- A category of both kinds of records becomes two. A category without records could be meant for either, so it becomes two as well.
INSERT INTO dbo.FinanceCategories (Kind, Type, Name, IsActive)
SELECT k.Kind, CASE WHEN k.Kind = 'Expense' THEN 'Other' WHEN n.Name LIKE '%tithe%' THEN 'Tithe' WHEN n.Name LIKE '%offering%' THEN 'Offering' WHEN n.Name LIKE '%donation%' THEN 'Donation' ELSE 'Other' END,
    n.Name, CASE WHEN EXISTS (SELECT 1 FROM dbo.Category c WHERE c.Name = n.Name) THEN 1 ELSE 0 END
FROM (SELECT Name FROM dbo.Category UNION SELECT Category FROM dbo.IncomeTbl UNION SELECT Category FROM dbo.ExpenseTbl) n
CROSS JOIN (VALUES ('Income'), ('Expense')) k (Kind)
CROSS APPLY (SELECT (SELECT COUNT(*) FROM dbo.IncomeTbl WHERE Category = n.Name) AS Income, (SELECT COUNT(*) FROM dbo.ExpenseTbl WHERE Category = n.Name) AS Expense) u
WHERE u.Income + u.Expense = 0 OR (k.Kind = 'Income' AND u.Income > 0) OR (k.Kind = 'Expense' AND u.Expense > 0)
ORDER BY k.Kind DESC, n.Name;
-- The old records do not say where the money was kept.
INSERT INTO dbo.FinanceAccounts (Name, Type, OpeningDate)
SELECT N'Main account', 'Cash', ISNULL(MIN(Date), DATEFROMPARTS(YEAR(GETDATE()), 1, 1)) FROM (SELECT Date FROM dbo.IncomeTbl UNION ALL SELECT Date FROM dbo.ExpenseTbl) d;
INSERT INTO dbo.FinanceTransactions (Kind, Seq, Date, Description, Amount, CategoryID, AccountID, MethodID, Status, CreatedBy, OldRecordID)
SELECT o.Kind, ROW_NUMBER() OVER (PARTITION BY o.Kind ORDER BY o.Date, o.ID), o.Date, o.Name, o.Amount, c.CategoryID, a.AccountID, m.MethodID, 'Posted', N'(earlier version)', o.ID
FROM (SELECT 'Income' AS Kind, IncomeID AS ID, Name, Amount, Category, Date FROM dbo.IncomeTbl
      UNION ALL SELECT 'Expense', ExpenseID, Name, Amount, Category, Date FROM dbo.ExpenseTbl) o
JOIN dbo.FinanceCategories c ON c.Kind = o.Kind AND c.Name = o.Category
CROSS JOIN dbo.FinanceAccounts a
JOIN dbo.PaymentMethods m ON m.Name = N'Not recorded';
'@
$compare = @'
SELECT COUNT(*) FROM (SELECT 'Income' AS Kind, IncomeID AS ID, Name, Amount, Category, Date FROM dbo.IncomeTbl UNION ALL SELECT 'Expense', ExpenseID, Name, Amount, Category, Date FROM dbo.ExpenseTbl) o
FULL JOIN (SELECT t.Kind, t.OldRecordID, t.Description, t.Amount, c.Name, t.Date FROM dbo.FinanceTransactions t JOIN dbo.FinanceCategories c ON c.CategoryID = t.CategoryID) n
  ON n.Kind = o.Kind AND n.OldRecordID = o.ID
WHERE o.ID IS NULL OR n.OldRecordID IS NULL OR o.Name <> n.Description COLLATE Latin1_General_BIN2 OR o.Amount <> n.Amount OR o.Category <> n.Name OR o.Date <> n.Date
'@
if ((New-Command $compare).ExecuteScalar()) { throw 'Finance records differ from their copies.' }
$records = (New-Command 'SELECT COUNT(*) FROM dbo.FinanceTransactions').ExecuteScalar()
Invoke-Sql 'DROP TABLE dbo.IncomeTbl, dbo.ExpenseTbl, dbo.Category'
Invoke-Sql @'
CREATE PROCEDURE dbo.CheckFinanceManager AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.IsChurchProgram() = 1 AND dbo.UserLevel('Finance') < 3
        THROW 50100, 'Only someone who manages the finances may do this. Nothing was saved.', 1;
END;
'@
Invoke-Sql @'
CREATE TRIGGER dbo.TR_FinancePeriods_Rules ON dbo.FinancePeriods AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted) RETURN;
    EXEC dbo.CheckFinanceManager;
    IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.PeriodID = i.PeriodID JOIN dbo.FinanceTransactions t ON t.Date BETWEEN i.StartDate AND i.EndDate
               WHERE i.IsClosed = 1 AND d.IsClosed = 0 AND t.Status = 'Pending')
        THROW 50112, 'Records in this month still wait for approval. Approve or reject them first.', 1;
END;
'@
Invoke-Sql @'
CREATE TRIGGER dbo.TR_FinanceSettings_Rules ON dbo.FinanceSettings AFTER INSERT, UPDATE, DELETE AS
    EXEC dbo.CheckFinanceManager;
'@
Invoke-Sql @'
-- The rules of the books. They hold for every program that writes to the table.
CREATE TRIGGER dbo.TR_FinanceTransactions_Rules ON dbo.FinanceTransactions AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @program bit = dbo.IsChurchProgram();
    IF NOT EXISTS (SELECT 1 FROM inserted)
    BEGIN
        IF @program = 1 AND EXISTS (SELECT 1 FROM deleted) THROW 50113, 'Financial records are never deleted. Void the record instead, with a reason.', 1;
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM (SELECT Date FROM inserted UNION SELECT Date FROM deleted) x WHERE NOT EXISTS (SELECT 1 FROM dbo.FinancePeriods p WHERE x.Date BETWEEN p.StartDate AND p.EndDate))
        THROW 50114, 'There is no financial year for this date. Add the year under Setup first.', 1;
    IF EXISTS (SELECT 1 FROM (SELECT Date FROM inserted UNION SELECT Date FROM deleted) x JOIN dbo.FinancePeriods p ON x.Date BETWEEN p.StartDate AND p.EndDate WHERE p.IsClosed = 1)
        THROW 50115, 'This month is closed, so its records cannot change. Reopen it under Setup, or use a later date.', 1;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.FinanceAccounts a ON a.AccountID IN (i.AccountID, i.ToAccountID) WHERE i.Date < a.OpeningDate)
        THROW 50116, 'The date is before the opening date of the account.', 1;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.FinanceCategories c ON c.CategoryID = i.CategoryID WHERE c.Kind <> i.Kind)
        THROW 50117, 'The category does not belong to this kind of record.', 1;
    IF EXISTS (SELECT 1 FROM deleted)
    BEGIN
        IF EXISTS (SELECT 1 FROM deleted d LEFT JOIN inserted i ON i.TransactionID = d.TransactionID
                   WHERE i.TransactionID IS NULL OR EXISTS (
                       SELECT d.Kind, d.Seq, d.Date, d.Description COLLATE Latin1_General_BIN2, d.Amount, d.CategoryID, d.AccountID, d.ToAccountID, d.MethodID, d.MemberID, d.Party COLLATE Latin1_General_BIN2, d.Reference COLLATE Latin1_General_BIN2, d.Notes COLLATE Latin1_General_BIN2, d.CreatedBy, d.CreatedAt
                       EXCEPT SELECT i.Kind, i.Seq, i.Date, i.Description COLLATE Latin1_General_BIN2, i.Amount, i.CategoryID, i.AccountID, i.ToAccountID, i.MethodID, i.MemberID, i.Party COLLATE Latin1_General_BIN2, i.Reference COLLATE Latin1_General_BIN2, i.Notes COLLATE Latin1_General_BIN2, i.CreatedBy, i.CreatedAt))
            THROW 50118, 'A saved record cannot be changed. Use Correct, which voids it and saves a new one.', 1;
        IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.TransactionID = i.TransactionID
                   WHERE NOT ((d.Status = 'Pending' AND i.Status IN ('Posted', 'Rejected', 'Void')) OR (d.Status = 'Posted' AND i.Status = 'Void')))
            THROW 50119, 'Someone has already dealt with this record. Refresh the list.', 1;
        IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.FinanceReconciledItems r ON r.TransactionID = i.TransactionID)
            THROW 50120, 'This record is part of a completed reconciliation. Undo the reconciliation first.', 1;
        IF @program = 1 AND EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.TransactionID = i.TransactionID
                                    WHERE NOT (d.Status = 'Pending' AND i.Status = 'Void' AND d.CreatedBy = dbo.AuditUser()))
            EXEC dbo.CheckFinanceManager;
        IF @program = 1 AND EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.TransactionID = i.TransactionID WHERE d.Status = 'Pending' AND i.Status = 'Posted' AND d.CreatedBy = dbo.AuditUser())
            THROW 50121, 'You entered this record, so someone else must approve it.', 1;
        IF @program = 1 AND EXISTS (SELECT 1 FROM inserted WHERE (Status IN ('Posted', 'Rejected') AND ISNULL(DecidedBy, '') <> dbo.AuditUser()) OR (Status = 'Void' AND ISNULL(VoidedBy, '') <> dbo.AuditUser()))
            THROW 50122, 'The name of the person who decided is missing.', 1;
        RETURN;
    END;
    IF @program = 1 AND EXISTS (SELECT 1 FROM inserted WHERE CreatedBy <> dbo.AuditUser() OR Status NOT IN ('Pending', 'Posted'))
        THROW 50122, 'The record does not name the person who entered it.', 1;
    IF @program = 1 AND EXISTS (SELECT 1 FROM inserted i JOIN dbo.FinanceSettings s ON i.Amount >= s.ApprovalLimit WHERE i.Kind = 'Expense' AND i.Status = 'Posted')
        THROW 50123, 'An expense of this size needs approval by a second person.', 1;
END;
'@
Invoke-Sql @'
DELETE FROM dbo.TableAreas WHERE TableName IN ('IncomeTbl', 'ExpenseTbl', 'Category');
INSERT INTO dbo.TableAreas (TableName, Area) VALUES ('FinanceAccounts', 'Finance'), ('PaymentMethods', 'Finance'), ('FinanceCategories', 'Finance'), ('FinanceYears', 'Finance'),
    ('FinancePeriods', 'Finance'), ('FinanceTransactions', 'Finance'), ('FinanceBudgets', 'Finance'), ('FinanceRecurring', 'Finance'), ('FinanceReconciliations', 'Finance'),
    ('FinanceReconciledItems', 'Finance'), ('FinanceSettings', 'Finance');
EXEC dbo.RefreshAuditTriggers;
'@
$script:replacedTables += 'IncomeTbl', 'ExpenseTbl', 'Category', 'TableAreas'
"Moved $records finance records into the new ledger. Every value was compared."
