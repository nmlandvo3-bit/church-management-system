# Brings the COVID-19 and visitor tables back EMPTY. Their records are only in the backup taken before the update.
foreach ($name in 'Sunday1', 'Sunday2', 'Sunday3', 'Sunday4', 'Sunday5', 'Guest') {
    $match = [regex]::Match([IO.File]::ReadAllText((Join-Path $PSScriptRoot '..\000_baseline_schema.sql')), "(?s)CREATE TABLE dbo\.\[$name\] \(.*?\r?\n\);?")
    if (-not $match.Success) { throw "The structure of $name was not found." }
    Invoke-Sql $match.Value
    Invoke-Sql "INSERT INTO dbo.TableAreas (TableName, Area, PrivateColumns) VALUES ('$name', 'Health', 'Temperature')"
}
Invoke-Sql "INSERT INTO dbo.RolePermissions (Role, Area, Level) SELECT Name, 'Health', CASE WHEN Name IN ('System Administrator', 'Church Administrator') THEN 3 WHEN Name = 'Church Secretary' THEN 2 ELSE 0 END FROM dbo.Roles"
Invoke-Sql 'EXEC dbo.RefreshAuditTriggers'
$script:replacedTables += 'TableAreas', 'RolePermissions'
