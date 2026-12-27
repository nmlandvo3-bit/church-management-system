<#
.SYNOPSIS
  Applies the numbered scripts in database\migrations, or undoes them with -Undo.
.DESCRIPTION
  1. Takes and verifies a full backup.
  2. Runs every script in one transaction.
  3. Compares every original column of every record with its value before the change.
  4. Saves the change only if nothing differs. Otherwise everything is cancelled.
  Close the church program on every computer first.
.EXAMPLE
  .\Update-ChurchDatabase.ps1 -Server '(localdb)\MSSQLLocalDB' -Database ChurchManagementDB -BackupFolder 'D:\Backups'
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Server,
    [Parameter(Mandatory)][string]$Database,
    [Parameter(Mandatory)][string]$BackupFolder,
    [switch]$Undo,
    [string]$RecordTo, # Also writes the statements of the updates to this file. Used by New-DatabaseScript.ps1 on an empty database.
    [int]$UndoTo = 0 # With -Undo: go back to this version instead of the original structure.
)
$ErrorActionPreference = 'Stop'

$builder = New-Object Data.SqlClient.SqlConnectionStringBuilder
$builder['Data Source'] = $Server
$builder['Initial Catalog'] = $Database
$builder['Integrated Security'] = $true
$builder['Pooling'] = $false
$connection = New-Object Data.SqlClient.SqlConnection $builder.ConnectionString
$script:transaction = $null
$script:replacedTables = @()
$script:afterCommit = @()
$script:lastAudit = 0

function New-Command([string]$Sql) {
    $command = $connection.CreateCommand()
    $command.CommandText = $Sql
    $command.CommandTimeout = 600
    $command.Transaction = $script:transaction
    $command
}
function Invoke-Sql([string]$Sql) {
    [void](New-Command $Sql).ExecuteNonQuery()
    if ($RecordTo -and $script:transaction) { [IO.File]::AppendAllText($RecordTo, $Sql.Trim() + "`nGO`n") }
}
function Get-Table([string]$Sql) {
    $table = New-Object Data.DataTable
    $reader = (New-Command $Sql).ExecuteReader()
    try { $table.Load($reader) } finally { $reader.Dispose() }
    , $table
}
function Format-Value($Value) {
    # The same value must look the same before and after a type change (500 = 500.00, date = its text).
    if ($Value -is [DBNull]) { return '<null>' }
    if ($Value -is [byte[]]) { return [Convert]::ToBase64String($Value) }
    if ($Value -is [decimal]) { return $Value.ToString('G29', [Globalization.CultureInfo]::InvariantCulture) }
    if ($Value -is [datetime]) {
        $format = if ($Value.TimeOfDay.Ticks -eq 0) { 'yyyy/MM/dd' } else { 'o' }
        return $Value.ToString($format, [Globalization.CultureInfo]::InvariantCulture)
    }
    [Convert]::ToString($Value, [Globalization.CultureInfo]::InvariantCulture)
}
function Get-Columns {
    $columns = @{}
    foreach ($row in (Get-Table @"
SELECT t.name AS TableName, c.name AS ColumnName FROM sys.tables t JOIN sys.columns c ON c.object_id = t.object_id
WHERE t.name <> 'SchemaVersions' AND c.is_computed = 0 ORDER BY t.name, c.column_id
"@).Rows) { $columns[$row.TableName] += @($row.ColumnName) }
    $columns
}
function Get-Fingerprint($Columns) {
    $sha = [Security.Cryptography.SHA256]::Create()
    $result = @{}
    foreach ($name in $Columns.Keys) {
        $list = ($Columns[$name] | ForEach-Object { '[' + $_.Replace(']', ']]') + ']' }) -join ', '
        # A script may add lines to the audit log. The lines that were there before must stay the same.
        $where = if ($name -eq 'AuditLog') { " WHERE AuditID <= $script:lastAudit" }
        $data = Get-Table "SELECT $list FROM dbo.[$($name.Replace(']', ']]'))]$where"
        [string[]]$lines = foreach ($row in $data.Rows) { ($row.ItemArray | ForEach-Object { $v = Format-Value $_; "$($v.Length):$v" }) -join '|' }
        if ($lines) { [Array]::Sort($lines, [StringComparer]::Ordinal) }
        $hash = [BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes(($lines -join "`n"))))
        $result[$name] = "$($data.Rows.Count) $hash"
    }
    $result
}

$folder = Join-Path $PSScriptRoot $(if ($Undo) { 'undo' } else { 'migrations' })
$connection.Open()
try {
    $hasVersions = (New-Command "SELECT OBJECT_ID('dbo.SchemaVersions')").ExecuteScalar() -isnot [DBNull]
    $done = @()
    if ($hasVersions) { $done = @((Get-Table 'SELECT Version FROM dbo.SchemaVersions').Rows | ForEach-Object { $_.Version }) }
    $scripts = @(Get-ChildItem $folder -File | Where-Object { $_.Extension -in '.sql', '.ps1' } | Sort-Object Name -Descending:$Undo |
        Where-Object { ($done -contains [int]$_.Name.Substring(0, 3)) -eq [bool]$Undo -and (-not $Undo -or [int]$_.Name.Substring(0, 3) -gt $UndoTo) })
    if ($scripts.Count -eq 0) { 'Nothing to do: the database is already in the requested state.'; return }

    New-Item -ItemType Directory -Force $BackupFolder | Out-Null
    $backup = Join-Path (Resolve-Path $BackupFolder).ProviderPath ("{0}_before_{1}_{2:yyyyMMdd_HHmmss}.bak" -f $Database, $(if ($Undo) { 'undo' } else { 'update' }), (Get-Date))
    $file = $backup.Replace("'", "''")
    Invoke-Sql "BACKUP DATABASE [$($Database.Replace(']', ']]'))] TO DISK = N'$file' WITH COPY_ONLY, CHECKSUM, INIT"
    Invoke-Sql "RESTORE VERIFYONLY FROM DISK = N'$file' WITH CHECKSUM"
    "Backup verified: $backup"

    $script:transaction = $connection.BeginTransaction([Data.IsolationLevel]::Serializable)
    Invoke-Sql 'SET XACT_ABORT ON'
    $columns = Get-Columns
    if ($Undo) {
        # Only columns that existed before the update can be compared after undoing it.
        $added = 'Damaged SrlNo', 'IncomeID', 'ExpenseID', 'MemberID', 'StaffID', 'TeacherID', 'AdmissionID', 'PreSchoolTeacherID', 'ServiceID'
        foreach ($name in @($columns.Keys)) { if ($name -ne 'KitchenDamaged') { $columns[$name] = @($columns[$name] | Where-Object { $added -notcontains $_ }) } }
    }
    if ($columns.ContainsKey('AuditLog')) { $script:lastAudit = (New-Command 'SELECT ISNULL(MAX(AuditID), 0) FROM dbo.AuditLog').ExecuteScalar() }
    $before = Get-Fingerprint $columns

    if (-not $hasVersions) { Invoke-Sql 'CREATE TABLE dbo.SchemaVersions (Version int NOT NULL CONSTRAINT PK_SchemaVersions PRIMARY KEY, Name varchar(100) NOT NULL, AppliedAt datetime2(0) NOT NULL DEFAULT SYSDATETIME())' }
    foreach ($script in $scripts) {
        if ($script.Extension -eq '.ps1') { . $script.FullName }
        else { foreach ($batch in [regex]::Split([IO.File]::ReadAllText($script.FullName), '(?mi)^\s*GO\s*$')) { if ($batch.Trim()) { Invoke-Sql $batch } } }
        $version = [int]$script.Name.Substring(0, 3)
        if ($Undo) { Invoke-Sql "DELETE FROM dbo.SchemaVersions WHERE Version = $version" }
        else { Invoke-Sql "INSERT INTO dbo.SchemaVersions (Version, Name) VALUES ($version, '$($script.BaseName)')" }
        "$(if ($Undo) { 'Undone' } else { 'Applied' }): $($script.BaseName)"
    }
    if ($Undo -and (New-Command 'SELECT COUNT(*) FROM dbo.SchemaVersions').ExecuteScalar() -eq 0) { Invoke-Sql 'DROP TABLE dbo.SchemaVersions' }

    foreach ($name in $script:replacedTables) { $columns.Remove($name); $before.Remove($name) }
    $after = Get-Fingerprint $columns
    $changed = @($before.Keys | Where-Object { $before[$_] -ne $after[$_] })
    if ($changed.Count) { throw "Records differ after the change in: $($changed -join ', ')" }
    $script:transaction.Commit()
    $script:transaction = $null
    foreach ($sql in $script:afterCommit) {
        $command = New-Command $sql
        [void]$command.Parameters.AddWithValue('@db', $Database)
        [void]$command.ExecuteNonQuery()
    }
    $rows = ($before.Values | ForEach-Object { [int]$_.Split(' ')[0] } | Measure-Object -Sum).Sum
    "Finished. $($before.Count) tables and $rows records compared: no differences."
}
catch {
    if ($script:transaction -and $script:transaction.Connection) { $script:transaction.Rollback() }
    Write-Error "Cancelled, nothing was changed. $($_.Exception.Message)"
}
finally { $connection.Dispose() }
