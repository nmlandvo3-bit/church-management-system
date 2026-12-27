# Permanently removes the COVID-19 and visitor tables. Their records can only come back from a backup.
$names = 'Sunday1', 'Sunday2', 'Sunday3', 'Sunday4', 'Sunday5', 'Guest'
$count = 0
foreach ($name in $names) {
    $count += (New-Command "SELECT COUNT(*) FROM dbo.$name").ExecuteScalar()
    Invoke-Sql "DROP TABLE dbo.$name"
}
Invoke-Sql "DELETE FROM dbo.TableAreas WHERE Area = 'Health'"
Invoke-Sql "DELETE FROM dbo.RolePermissions WHERE Area = 'Health'"
Invoke-Sql "EXEC dbo.WriteAudit 'Removed', N'COVID-19 and visitor tables: $count record(s)'"
$script:replacedTables += $names + 'TableAreas', 'RolePermissions'
"Removed $($names.Count) COVID-19 and visitor tables with $count record(s)."
