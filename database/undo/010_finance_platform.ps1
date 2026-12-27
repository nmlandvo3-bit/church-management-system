# Rebuilds IncomeTbl, ExpenseTbl and Category from the ledger, including records entered after the update.
# The old tables cannot hold accounts, payment methods, givers, budgets or voided records: those stay only in the backup this tool has just made.
$blocks = @{
    'There are transfers between accounts, which the old tables cannot hold.' = "SELECT COUNT(*) FROM dbo.FinanceTransactions WHERE Kind = 'Transfer' AND Status = 'Posted'"
    'Some records wait for approval. Approve or reject them first.'            = "SELECT COUNT(*) FROM dbo.FinanceTransactions WHERE Status = 'Pending'"
    'A description is too long, or has letters the old tables cannot hold.'     = "SELECT COUNT(*) FROM dbo.FinanceTransactions WHERE Status = 'Posted' AND (LEN(Description) > 50 OR CONVERT(varchar(100), Description) <> Description COLLATE Latin1_General_BIN2)"
    'A category name has letters the old tables cannot hold.'                   = "SELECT COUNT(*) FROM dbo.FinanceCategories WHERE CONVERT(varchar(50), Name) <> Name COLLATE Latin1_General_BIN2"
}
foreach ($reason in $blocks.Keys) { if ((New-Command $blocks[$reason]).ExecuteScalar()) { throw $reason } }
Invoke-Sql @'
CREATE TABLE dbo.IncomeTbl (Name varchar(50) NOT NULL, Amount decimal(18, 2) NOT NULL, Category varchar(50) NOT NULL, Date date NOT NULL, Date1 varchar(50) NULL, Date2 varchar(50) NULL, Surplus varchar(50) NULL,
    IncomeID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_IncomeTbl PRIMARY KEY CLUSTERED);
CREATE TABLE dbo.ExpenseTbl (Name varchar(50) NOT NULL, Amount decimal(18, 2) NOT NULL, Category varchar(50) NOT NULL, Date date NOT NULL, Date1 varchar(50) NULL, Date2 varchar(50) NULL,
    ExpenseID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ExpenseTbl PRIMARY KEY CLUSTERED);
CREATE TABLE dbo.Category (Name varchar(50) NOT NULL);
CREATE UNIQUE INDEX UX_Category_Name ON dbo.Category (Name);
'@
Invoke-Sql @'
INSERT INTO dbo.Category (Name) SELECT Name FROM dbo.FinanceCategories WHERE IsActive = 1 GROUP BY Name;
SET IDENTITY_INSERT dbo.IncomeTbl ON;
INSERT INTO dbo.IncomeTbl (IncomeID, Name, Amount, Category, Date)
SELECT ISNULL(t.OldRecordID, 1000000 + t.Seq), t.Description, t.Amount, c.Name, t.Date FROM dbo.FinanceTransactions t JOIN dbo.FinanceCategories c ON c.CategoryID = t.CategoryID WHERE t.Kind = 'Income' AND t.Status = 'Posted';
SET IDENTITY_INSERT dbo.IncomeTbl OFF;
SET IDENTITY_INSERT dbo.ExpenseTbl ON;
INSERT INTO dbo.ExpenseTbl (ExpenseID, Name, Amount, Category, Date)
SELECT ISNULL(t.OldRecordID, 1000000 + t.Seq), t.Description, t.Amount, c.Name, t.Date FROM dbo.FinanceTransactions t JOIN dbo.FinanceCategories c ON c.CategoryID = t.CategoryID WHERE t.Kind = 'Expense' AND t.Status = 'Posted';
SET IDENTITY_INSERT dbo.ExpenseTbl OFF;
'@
Invoke-Sql @'
DROP VIEW dbo.FinanceLedger;
DROP TABLE dbo.FinanceReconciledItems, dbo.FinanceReconciliations, dbo.FinanceTransactions, dbo.FinanceRecurring, dbo.FinanceBudgets, dbo.FinancePeriods, dbo.FinanceYears, dbo.FinanceCategories, dbo.PaymentMethods, dbo.FinanceAccounts, dbo.FinanceSettings;
DROP PROCEDURE dbo.AddFinanceYear, dbo.CheckFinanceManager;
DELETE FROM dbo.TableAreas WHERE TableName LIKE 'Finance%' OR TableName = 'PaymentMethods';
INSERT INTO dbo.TableAreas (TableName, Area) VALUES ('IncomeTbl', 'Finance'), ('ExpenseTbl', 'Finance'), ('Category', 'Finance');
EXEC dbo.RefreshAuditTriggers;
'@
$script:replacedTables += 'FinanceReconciledItems', 'FinanceReconciliations', 'FinanceTransactions', 'FinanceRecurring', 'FinanceBudgets', 'FinancePeriods', 'FinanceYears', 'FinanceCategories', 'PaymentMethods', 'FinanceAccounts', 'FinanceSettings', 'TableAreas'
'Moved the posted records back into the old tables.'
