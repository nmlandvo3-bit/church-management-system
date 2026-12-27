<#
.SYNOPSIS
  Writes ChurchManagementSystem.Core\new_database.sql, the script that creates the empty database of a new installation.
.DESCRIPTION
  Runs the baseline and every update on an empty temporary database and records the statements. Run it again after adding an update:
  an automated test fails until the script matches. It never touches a database with records.
#>
[CmdletBinding()]
param([string]$Instance = 'ChurchTests')
$ErrorActionPreference = 'Stop'
if ($Instance -eq 'MSSQLLocalDB') { throw 'That instance may hold a church database that is in use.' }
sqllocaldb create $Instance | Out-Null
$server = "(localdb)\$Instance"
$name = 'ChurchScript_' + [guid]::NewGuid().ToString('N')
$folder = Join-Path ([IO.Path]::GetTempPath()) $name
New-Item -ItemType Directory $folder | Out-Null
$recorded = Join-Path $folder 'recorded.sql'
function Invoke-Batches([string]$Database, [string]$Sql) {
    $connection = New-Object Data.SqlClient.SqlConnection "Data Source=$server;Initial Catalog=$Database;Integrated Security=True;Pooling=False;Connect Timeout=60"
    try {
        $connection.Open()
        foreach ($batch in [regex]::Split($Sql, '(?mi)^\s*GO\s*$')) {
            if (-not $batch.Trim()) { continue }
            $command = $connection.CreateCommand(); $command.CommandText = $batch; $command.CommandTimeout = 120
            [void]$command.ExecuteNonQuery()
        }
    }
    finally { $connection.Dispose() }
}
try {
    Invoke-Batches master "CREATE DATABASE [$name] ON (NAME = d, FILENAME = '$folder\d.mdf') LOG ON (NAME = l, FILENAME = '$folder\l.ldf') COLLATE Latin1_General_CI_AS"
    $baseline = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '000_baseline_schema.sql'))
    Invoke-Batches $name $baseline
    $output = & (Join-Path $PSScriptRoot 'Update-ChurchDatabase.ps1') -Server $server -Database $name -BackupFolder $folder -RecordTo $recorded
    if (-not ($output -match 'no differences')) { throw "The updates failed: $output" }
    $text = "-- Made by database\New-DatabaseScript.ps1. Do not edit: add an update script and run that tool again.`nGO`n" + $baseline.TrimEnd() + "`nGO`n" + [IO.File]::ReadAllText($recorded)
    $target = Join-Path (Split-Path $PSScriptRoot) 'ChurchManagementSystem.Core\new_database.sql'
    [IO.File]::WriteAllText($target, $text.Replace("`r`n", "`n"), (New-Object Text.UTF8Encoding $false))
    "Written: $target"
}
finally {
    Invoke-Batches master "IF DB_ID('$name') IS NOT NULL BEGIN ALTER DATABASE [$name] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$name] END"
    Remove-Item -LiteralPath $folder -Recurse -Force
}
