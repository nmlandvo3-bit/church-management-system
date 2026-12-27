# Rebuilds the 24 old asset tables, including anything entered after the update.
# Stops, and changes nothing, if a newer value would not fit the old tables.
. (Join-Path $PSScriptRoot '..\asset_checks.ps1')
if ((New-Command "SELECT COUNT(*) FROM dbo.AssetCategories WHERE CategoryID NOT IN (1, 2, 3, 4)").ExecuteScalar()) { throw 'There is a new asset category, which the old tables cannot hold.' }
foreach ($kind in $assetKinds) {
    $id = $kind.ID; $p = $kind.Prefix; $h = $kind.History
    $missing = if ($p -in 'Kitchen', 'Tool') { 100 } else { 300 }
    $pk = @{ Kitchen = 'PK_KitchenCodes_1' }[$p]; if (-not $pk) { $pk = "PK_${p}Codes" }
    $loanColumns = 'Borrowed_To varchar(50) NOT NULL, Barcode int NOT NULL, Quantity int NOT NULL, Date varchar(50) NULL, ID varchar(50) NULL, [Mobile No] varchar(50) NULL, Telephone varchar(50) NULL, [Physical Address] varchar(100) NULL, [Seriel Numbers] varchar(300) NULL, SysStartTime datetime2 NOT NULL, SysEndTime datetime2 NOT NULL'
    $loanFields = '[Borrow ID], Borrowed_To, Barcode, Quantity, Date, ID, [Mobile No], Telephone, [Physical Address], [Seriel Numbers], SysStartTime, SysEndTime'
    $values = 'ISNULL(x.OldNumber, 1000000 + x.LoanID), x.BorrowedTo, a.Code, x.Quantity, CONVERT(varchar(10), x.LoanDate, 23), x.IdNumber, x.Mobile, x.Telephone, x.Address, x.SerialNumbers, x.SysStartTime, x.SysEndTime'
    $join = "JOIN dbo.Assets a ON a.AssetID = x.AssetID AND a.CategoryID = $id"
    Invoke-Sql @"
CREATE TABLE dbo.${p}Codes (Barcode int IDENTITY(1, 1) NOT NULL CONSTRAINT $pk PRIMARY KEY, Name varchar(50) NOT NULL);
CREATE TABLE dbo.AddNew$p (Barcode int NOT NULL, Asset_Name varchar(50) NOT NULL, Quantity int NOT NULL, [Registered Date] varchar(50) NOT NULL);
CREATE TABLE dbo.${p}Borrowed ([Borrow ID] int IDENTITY(1, 1) NOT NULL PRIMARY KEY, $loanColumns);
CREATE TABLE dbo.$h ([Borrow ID] int NOT NULL, $loanColumns);
CREATE TABLE dbo.${p}Returned (Name varchar(50) NOT NULL, Barcode int NOT NULL, Quantity int NOT NULL, [Returned Date] varchar(50) NOT NULL, [Missing SrlNumber] varchar($missing) NULL);
CREATE TABLE dbo.${p}Damaged (Barcode int NOT NULL, Quantity int NOT NULL, [Registered Date] varchar(50) NOT NULL, [Damaged SrlNo] varchar(100) NULL);
"@
    Invoke-Sql @"
SET IDENTITY_INSERT dbo.${p}Codes ON;
INSERT INTO dbo.${p}Codes (Barcode, Name) SELECT Code, Name FROM dbo.Assets WHERE CategoryID = $id;
SET IDENTITY_INSERT dbo.${p}Codes OFF;
DECLARE @last int = (SELECT NextCode - 1 FROM dbo.AssetCategories WHERE CategoryID = $id);
IF @last > 0 DBCC CHECKIDENT ('dbo.${p}Codes', RESEED, @last) WITH NO_INFOMSGS;
INSERT INTO dbo.AddNew$p SELECT Code, Name, Quantity, CONVERT(varchar(10), RegisteredDate, 23) FROM dbo.Assets WHERE CategoryID = $id AND Quantity IS NOT NULL;
SET IDENTITY_INSERT dbo.${p}Borrowed ON;
INSERT INTO dbo.${p}Borrowed ($loanFields) SELECT $values FROM dbo.AssetLoans x $join;
SET IDENTITY_INSERT dbo.${p}Borrowed OFF;
INSERT INTO dbo.$h ($loanFields) SELECT $values FROM dbo.AssetLoanHistory x $join;
INSERT INTO dbo.${p}Returned SELECT x.ReturnedBy, a.Code, x.Quantity, CONVERT(varchar(10), x.ReturnDate, 23), x.MissingSerials FROM dbo.AssetReturns x $join;
INSERT INTO dbo.${p}Damaged SELECT a.Code, x.Quantity, CONVERT(varchar(10), x.DamageDate, 23), x.DamagedSerials FROM dbo.AssetDamage x $join;
"@
}
$records = Compare-Assets
foreach ($kind in $assetKinds) {
    $p = $kind.Prefix
    Invoke-Sql "ALTER TABLE dbo.${p}Borrowed ADD PERIOD FOR SYSTEM_TIME (SysStartTime, SysEndTime)"
    Invoke-Sql "ALTER TABLE dbo.${p}Borrowed SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.$($kind.History), DATA_CONSISTENCY_CHECK = ON))"
    foreach ($table in "${p}Codes", "AddNew$p", "${p}Borrowed", "${p}Returned", "${p}Damaged") { Invoke-Sql "INSERT INTO dbo.TableAreas (TableName, Area) VALUES ('$table', 'Assets')" }
}
Invoke-Sql 'ALTER TABLE dbo.AssetLoans SET (SYSTEM_VERSIONING = OFF)'
foreach ($table in 'AssetDamage', 'AssetReturns', 'AssetLoans', 'AssetLoanHistory', 'Assets', 'AssetCategories') {
    Invoke-Sql "DROP TABLE dbo.$table; DELETE FROM dbo.TableAreas WHERE TableName = '$table'"
    $script:replacedTables += $table
}
Invoke-Sql 'EXEC dbo.RefreshAuditTriggers'
$script:replacedTables += 'TableAreas'
"Moved $records asset records back into the 24 old tables. Every value was compared."
