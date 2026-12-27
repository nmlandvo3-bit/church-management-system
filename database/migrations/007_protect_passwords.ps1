# Moves the existing logins to dbo.Users with protected passwords, then removes the readable ones.
# Every existing login becomes a System Administrator, because that is the access it has today.
# This runs inside the transaction of Update-ChurchDatabase.ps1.
Add-Type -Path (Join-Path $PSScriptRoot '..\..\ChurchManagementSystem.Core\PasswordHasher.cs')
$logins = Get-Table 'SELECT username, password FROM dbo.Login'
foreach ($login in $logins.Rows) {
    $hash = [ChurchManagementSystem.Core.PasswordHasher]::HashExisting($login.password)
    if (-not [ChurchManagementSystem.Core.PasswordHasher]::Verify($login.password, $hash)) { throw 'A protected password could not be checked.' }
    $command = New-Command "INSERT INTO dbo.Users (Username, PasswordHash, Role) VALUES (@u, @h, 'System Administrator')"
    [void]$command.Parameters.AddWithValue('@u', $login.username)
    [void]$command.Parameters.AddWithValue('@h', $hash)
    [void]$command.ExecuteNonQuery()
}
if ((New-Command 'SELECT COUNT(*) FROM dbo.Users').ExecuteScalar() -ne $logins.Rows.Count) { throw 'Not every login was moved.' }
Invoke-Sql 'DROP TABLE dbo.Login'
$script:replacedTables += 'Login'
$script:afterCommit += 'EXEC sys.sp_clean_db_free_space @dbname = @db'
"Moved $($logins.Rows.Count) login(s) to protected storage. Table Login is replaced by Users."
