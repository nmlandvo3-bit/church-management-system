# Replaces 24 asset tables (six for each of the four categories) with one shared set.
# Every old value is compared with its copy before the old tables are removed.
. (Join-Path $PSScriptRoot '..\asset_checks.ps1')
Invoke-Sql @'
CREATE TABLE dbo.AssetCategories (
    CategoryID int NOT NULL CONSTRAINT PK_AssetCategories PRIMARY KEY,
    Name nvarchar(50) NOT NULL CONSTRAINT UX_AssetCategories_Name UNIQUE,
    NextCode int NOT NULL,
    MobileRequired bit NOT NULL,          -- When lending.
    MissingSerialsRequired bit NOT NULL); -- When an item comes back.
CREATE TABLE dbo.Assets (
    AssetID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Assets PRIMARY KEY,
    CategoryID int NOT NULL CONSTRAINT FK_Assets_Categories REFERENCES dbo.AssetCategories (CategoryID),
    Code int NOT NULL,
    Name nvarchar(100) NOT NULL,
    Quantity int NULL CONSTRAINT CK_Assets_Quantity CHECK (Quantity >= 0), -- Available now. Empty until stock is added.
    RegisteredDate date NULL,
    CONSTRAINT UX_Assets_Code UNIQUE (CategoryID, Code),
    CONSTRAINT UX_Assets_Name UNIQUE (CategoryID, Name));
CREATE TABLE dbo.AssetLoans (
    LoanID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_AssetLoans PRIMARY KEY,
    AssetID int NOT NULL CONSTRAINT FK_AssetLoans_Assets REFERENCES dbo.Assets (AssetID),
    BorrowedTo nvarchar(100) NOT NULL,
    Quantity int NOT NULL CONSTRAINT CK_AssetLoans_Quantity CHECK (Quantity >= 0), -- Still out.
    LoanDate date NULL,
    IdNumber nvarchar(50) NULL,
    Mobile nvarchar(50) NULL,
    Telephone nvarchar(50) NULL,
    Address nvarchar(250) NULL,
    SerialNumbers nvarchar(300) NULL,
    OldNumber int NULL, -- The number this loan had in its old category table.
    SysStartTime datetime2 NOT NULL,
    SysEndTime datetime2 NOT NULL);
CREATE INDEX IX_AssetLoans_Asset ON dbo.AssetLoans (AssetID, BorrowedTo);
CREATE TABLE dbo.AssetLoanHistory (
    LoanID int NOT NULL, AssetID int NOT NULL, BorrowedTo nvarchar(100) NOT NULL, Quantity int NOT NULL, LoanDate date NULL,
    IdNumber nvarchar(50) NULL, Mobile nvarchar(50) NULL, Telephone nvarchar(50) NULL, Address nvarchar(250) NULL,
    SerialNumbers nvarchar(300) NULL, OldNumber int NULL, SysStartTime datetime2 NOT NULL, SysEndTime datetime2 NOT NULL);
CREATE TABLE dbo.AssetReturns (
    ReturnID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_AssetReturns PRIMARY KEY,
    AssetID int NOT NULL CONSTRAINT FK_AssetReturns_Assets REFERENCES dbo.Assets (AssetID),
    ReturnedBy nvarchar(100) NOT NULL,
    Quantity int NOT NULL CONSTRAINT CK_AssetReturns_Quantity CHECK (Quantity >= 0),
    ReturnDate date NOT NULL,
    MissingSerials nvarchar(300) NULL);
CREATE INDEX IX_AssetReturns_Asset ON dbo.AssetReturns (AssetID, ReturnedBy);
CREATE TABLE dbo.AssetDamage (
    DamageID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_AssetDamage PRIMARY KEY,
    AssetID int NOT NULL CONSTRAINT FK_AssetDamage_Assets REFERENCES dbo.Assets (AssetID),
    Quantity int NOT NULL CONSTRAINT CK_AssetDamage_Quantity CHECK (Quantity >= 0),
    DamageDate date NOT NULL,
    DamagedSerials nvarchar(100) NULL);
CREATE INDEX IX_AssetDamage_Asset ON dbo.AssetDamage (AssetID);
CREATE TABLE #loans (LoanID int IDENTITY(1, 1) PRIMARY KEY, CategoryID int NOT NULL, OldNumber int NOT NULL);
'@
foreach ($kind in $assetKinds) {
    $id = $kind.ID; $p = $kind.Prefix; $h = $kind.History
    $rule = [int]($kind.Name -eq 'Furniture') # Only the old furniture screens required these two fields.
    $loanFields = 'AssetID, BorrowedTo, Quantity, LoanDate, IdNumber, Mobile, Telephone, Address, SerialNumbers, OldNumber, SysStartTime, SysEndTime'
    $values = 'a.AssetID, b.Borrowed_To, b.Quantity, CONVERT(date, b.Date, 23), b.ID, b.[Mobile No], b.Telephone, b.[Physical Address], b.[Seriel Numbers], b.[Borrow ID], b.SysStartTime, b.SysEndTime'
    $join = "JOIN dbo.Assets a ON a.CategoryID = $id AND a.Code = b.Barcode"
    $loan = "JOIN #loans n ON n.CategoryID = $id AND n.OldNumber = b.[Borrow ID]"
    # NextCode continues the old numbering, so the code of a deleted item is never given to another item.
    Invoke-Sql @"
INSERT INTO dbo.AssetCategories (CategoryID, Name, NextCode, MobileRequired, MissingSerialsRequired)
SELECT $id, N'$($kind.Name)', ISNULL(CONVERT(int, last_value), 0) + 1, $rule, $rule FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.${p}Codes');
INSERT INTO dbo.Assets (CategoryID, Code, Name, Quantity, RegisteredDate)
SELECT $id, c.Barcode, c.Name, s.Quantity, CONVERT(date, s.[Registered Date], 23) FROM dbo.${p}Codes c LEFT JOIN dbo.AddNew$p s ON s.Barcode = c.Barcode ORDER BY c.Barcode;
INSERT INTO #loans (CategoryID, OldNumber)
SELECT $id, x.Number FROM (SELECT [Borrow ID] FROM dbo.${p}Borrowed UNION SELECT [Borrow ID] FROM dbo.$h) x (Number) ORDER BY x.Number;
SET IDENTITY_INSERT dbo.AssetLoans ON;
INSERT INTO dbo.AssetLoans (LoanID, $loanFields) SELECT n.LoanID, $values FROM dbo.${p}Borrowed b $join $loan;
SET IDENTITY_INSERT dbo.AssetLoans OFF;
INSERT INTO dbo.AssetLoanHistory (LoanID, $loanFields) SELECT n.LoanID, $values FROM dbo.$h b $join $loan;
INSERT INTO dbo.AssetReturns (AssetID, ReturnedBy, Quantity, ReturnDate, MissingSerials)
SELECT a.AssetID, b.Name, b.Quantity, CONVERT(date, b.[Returned Date], 23), b.[Missing SrlNumber] FROM dbo.${p}Returned b $join;
INSERT INTO dbo.AssetDamage (AssetID, Quantity, DamageDate, DamagedSerials)
SELECT a.AssetID, b.Quantity, CONVERT(date, b.[Registered Date], 23), b.[Damaged SrlNo] FROM dbo.${p}Damaged b $join;
"@
}
$records = Compare-Assets
Invoke-Sql @'
-- A deleted loan can have the highest number, and a number in the history must never be used again.
DECLARE @last int = (SELECT ISNULL(MAX(LoanID), 0) FROM #loans);
IF @last > 0 DBCC CHECKIDENT ('dbo.AssetLoans', RESEED, @last) WITH NO_INFOMSGS;
DROP TABLE #loans;
ALTER TABLE dbo.AssetLoans ADD PERIOD FOR SYSTEM_TIME (SysStartTime, SysEndTime);
'@
Invoke-Sql 'ALTER TABLE dbo.AssetLoans SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.AssetLoanHistory, DATA_CONSISTENCY_CHECK = ON))'
foreach ($kind in $assetKinds) {
    $p = $kind.Prefix
    Invoke-Sql "ALTER TABLE dbo.${p}Borrowed SET (SYSTEM_VERSIONING = OFF)"
    foreach ($table in "${p}Codes", "AddNew$p", "${p}Borrowed", $kind.History, "${p}Returned", "${p}Damaged") {
        Invoke-Sql "DROP TABLE dbo.$table; DELETE FROM dbo.TableAreas WHERE TableName = '$table'"
        $script:replacedTables += $table
    }
}
Invoke-Sql "INSERT INTO dbo.TableAreas (TableName, Area) VALUES ('AssetCategories', 'Assets'), ('Assets', 'Assets'), ('AssetLoans', 'Assets'), ('AssetReturns', 'Assets'), ('AssetDamage', 'Assets')"
Invoke-Sql 'EXEC dbo.RefreshAuditTriggers'
$script:replacedTables += 'TableAreas'
"Moved $records asset records from 24 tables into 6. Every value was compared."
