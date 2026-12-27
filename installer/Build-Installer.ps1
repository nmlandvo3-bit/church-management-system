<#
.SYNOPSIS
  Collects the Release build, checks that it holds nothing private, and makes the installer.
.DESCRIPTION
  Build the solution in Release first. Needs Inno Setup 6 (jrsoftware.org) and Microsoft's SqlLocalDB.msi.
.EXAMPLE
  .\Build-Installer.ps1
#>
[CmdletBinding()]
param(
    [string]$InnoCompiler,
    [string]$LocalDbInstaller,
    [string]$OutputFolder,
    [switch]$CollectOnly
)
$ErrorActionPreference = 'Stop'
if (-not $OutputFolder) { $OutputFolder = Join-Path $PSScriptRoot 'output' }
$project = Join-Path (Split-Path $PSScriptRoot) 'Church Management System'
$release = Join-Path $project 'bin\Release'
$exe = Join-Path $release 'Church Management System.exe'
if (-not (Test-Path $exe)) { throw 'Build the solution in Release first.' }

if (-not $LocalDbInstaller) {
    # Visual Studio keeps Microsoft's own copy.
    $LocalDbInstaller = Get-ChildItem "$env:ProgramData\Microsoft\VisualStudio\Packages" -Directory -Filter 'Microsoft.SqlServer.SqlLocalDb*' -ErrorAction SilentlyContinue |
        ForEach-Object { Join-Path $_.FullName 'SqlLocalDB.msi' } | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -Last 1
    if (-not $LocalDbInstaller) { throw 'SqlLocalDB.msi was not found. Give its location with -LocalDbInstaller.' }
}
$signature = Get-AuthenticodeSignature -LiteralPath $LocalDbInstaller
if ($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notmatch 'O=Microsoft Corporation') { throw 'SqlLocalDB.msi is not signed by Microsoft.' }

# Only program files. Symbols and documentation files are for developers.
$files = Join-Path $PSScriptRoot 'files'
if (Test-Path $files) { Remove-Item -LiteralPath $files -Recurse -Force }
New-Item -ItemType Directory $files | Out-Null
foreach ($file in Get-ChildItem $release -Recurse -File) {
    if ($file.Extension -notin '.exe', '.dll', '.config') { continue }
    $target = Join-Path $files $file.FullName.Substring($release.Length + 1)
    New-Item -ItemType Directory -Force (Split-Path $target) | Out-Null
    Copy-Item -LiteralPath $file.FullName $target
}

$config = [xml](Get-Content (Join-Path $files 'Church Management System.exe.config') -Raw)
$connections = @($config.configuration.connectionStrings.add)
if ($connections.Count -ne 1 -or $connections[0].connectionString -match 'password|pwd|user id' -or $connections[0].connectionString -notmatch '\(localdb\)\\MSSQLLocalDB;Initial Catalog=ChurchManagementDB;') { throw 'The connection string is not the standard one.' }
$settings = @($config.configuration.appSettings.add | ForEach-Object { $_.key })
if (($settings -join ',') -ne 'IdleLockMinutes') { throw "App.config holds unexpected settings: $($settings -join ', ')" }
foreach ($needed in 'Church Management System.exe', 'ChurchManagementSystem.Core.dll') { if (-not (Test-Path (Join-Path $files $needed))) { throw "$needed is missing." } }

$version = [Diagnostics.FileVersionInfo]::GetVersionInfo($exe)
$version = '{0}.{1}.{2}' -f $version.FileMajorPart, $version.FileMinorPart, $version.FileBuildPart
$all = Get-ChildItem $files -Recurse -File
"Collected version ${version}: $($all.Count) files, $([math]::Round(($all | Measure-Object Length -Sum).Sum / 1MB, 1)) MB"
if ($CollectOnly) { return }

if (-not $InnoCompiler) {
    $InnoCompiler = "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe", "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe", "$env:ProgramFiles\Inno Setup 6\ISCC.exe" | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $InnoCompiler) { throw 'Inno Setup 6 is not installed. Get it from jrsoftware.org.' }
}
& $InnoCompiler /Qp "/DAppVersion=$version" "/DFilesFolder=$files" "/DLocalDbFile=$LocalDbInstaller" "/DOutputFolder=$OutputFolder" "/DIconFile=$(Join-Path $project 'church.ico')" (Join-Path $PSScriptRoot 'ChurchManagementSystem.iss')
if ($LASTEXITCODE) { throw "Inno Setup stopped with code $LASTEXITCODE." }
$setup = Join-Path $OutputFolder "ChurchManagementSystem-Setup-$version.exe"
"Installer: $setup, $([math]::Round((Get-Item $setup).Length / 1MB, 1)) MB, SHA256 $((Get-FileHash $setup).Hash)"
