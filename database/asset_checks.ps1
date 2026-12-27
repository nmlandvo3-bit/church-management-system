# Used by 009 in both directions: reads the old and the new asset tables in the same shape, so they can be compared exactly.
$assetKinds = @(
    @{ ID = 1; Name = 'Furniture';   Prefix = 'Furni';   History = 'FurnitureHistory' },
    @{ ID = 2; Name = 'Instruments'; Prefix = 'Instru';  History = 'InstruHistory' },
    @{ ID = 3; Name = 'Kitchen';     Prefix = 'Kitchen'; History = 'KitchenHistory' },
    @{ ID = 4; Name = 'Tools';       Prefix = 'Tool';    History = 'ToolHistory' })
function Get-Lines([string]$Sql) {
    $data = Get-Table $Sql
    [string[]]$lines = @(foreach ($row in $data.Rows) { ($row.ItemArray | ForEach-Object { $v = Format-Value $_; "$($v.Length):$v" }) -join '|' })
    [Array]::Sort($lines, [StringComparer]::Ordinal)
    "$($lines.Count)`n" + ($lines -join "`n")
}
function Compare-Assets {
    $records = 0
    foreach ($kind in $assetKinds) {
        $p = $kind.Prefix
        $from = "JOIN dbo.Assets a ON a.AssetID = x.AssetID WHERE a.CategoryID = $($kind.ID)"
        $number = 'ISNULL(x.OldNumber, 1000000 + x.LoanID)'
        $old = 'Borrowed_To, Barcode, Quantity, Date, ID, [Mobile No], Telephone, [Physical Address], [Seriel Numbers], SysStartTime, SysEndTime'
        $new = 'x.BorrowedTo, a.Code, x.Quantity, CONVERT(varchar(10), x.LoanDate, 23), x.IdNumber, x.Mobile, x.Telephone, x.Address, x.SerialNumbers, x.SysStartTime, x.SysEndTime'
        $pairs = @(
            @('items', "SELECT Barcode, Name FROM dbo.${p}Codes", "SELECT Code, Name FROM dbo.Assets WHERE CategoryID = $($kind.ID)"),
            @('stock', "SELECT Barcode, Asset_Name, Quantity, [Registered Date] FROM dbo.AddNew$p", "SELECT Code, Name, Quantity, CONVERT(varchar(10), RegisteredDate, 23) FROM dbo.Assets WHERE CategoryID = $($kind.ID) AND Quantity IS NOT NULL"),
            @('loans', "SELECT [Borrow ID], $old FROM dbo.${p}Borrowed", "SELECT $number, $new FROM dbo.AssetLoans x $from"),
            @('loan history', "SELECT [Borrow ID], $old FROM dbo.$($kind.History)", "SELECT $number, $new FROM dbo.AssetLoanHistory x $from"),
            @('returns', "SELECT Name, Barcode, Quantity, [Returned Date], [Missing SrlNumber] FROM dbo.${p}Returned", "SELECT x.ReturnedBy, a.Code, x.Quantity, CONVERT(varchar(10), x.ReturnDate, 23), x.MissingSerials FROM dbo.AssetReturns x $from"),
            @('damage', "SELECT Barcode, Quantity, [Registered Date], [Damaged SrlNo] FROM dbo.${p}Damaged", "SELECT a.Code, x.Quantity, CONVERT(varchar(10), x.DamageDate, 23), x.DamagedSerials FROM dbo.AssetDamage x $from"))
        foreach ($pair in $pairs) {
            $lines = Get-Lines $pair[1]
            if ($lines -cne (Get-Lines $pair[2])) { throw "$($kind.Name) $($pair[0]) would not be copied exactly." }
            $records += [int]$lines.Split("`n")[0]
        }
    }
    $records
}
