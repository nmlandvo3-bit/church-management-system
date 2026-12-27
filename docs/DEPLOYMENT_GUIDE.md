# Installation guide

## For the person who installs the program

**You need** Windows 10 (version 1809 or later) or Windows 11, 64-bit, and someone who can approve an installation as administrator. No internet connection is needed.

1. Copy `ChurchManagementSystem-Setup-2.0.0.exe` to the computer and open it. The file has no paid signing certificate, so Windows may say that the publisher is unknown. Only continue if you got the file directly from someone you trust.
2. Follow the steps. The database engine (Microsoft SQL Server LocalDB) is installed as well if the computer does not have one.
3. Open **Church Management System**. The first time, it asks for the name of the church, a user name and a password. That person becomes the first System Administrator. Leave the example records out for a real church.

   ![First-time setup](pictures/setup.png)
4. Sign in, write down the recovery code and lock it away.
5. Under **Administration > Users and roles**, add the other people, and make one of them a second System Administrator.
6. Under **Administration > Email settings**, set up email if you want to send it.

### Good to know

- **Every computer has its own records**, and so does every Windows account on it. Two computers do not share records.
- **Moving to another computer:** make a backup under **Administration > Backup and restore**, install the program on the other computer, do the first-time setup, and restore the backup there. The user accounts of the backup then apply.
- **Installing a newer version:** close the program and open the new installer. The records are not changed. An older version is refused.
- **Uninstalling** removes the program only. Records and email settings stay in `AppData\Local\ChurchManagementStandalone` of each person. Before you give a computer away, make a backup and choose **Remove** under Email settings.
- **"The church database must be updated"** means that a newer program found older records. Do not delete anything. The developer updates the database with `database\Update-ChurchDatabase.ps1`, which makes a backup first.

## For the developer

1. Raise `AssemblyFileVersion` in `Church Management System\Properties\AssemblyInfo.cs`. The installer takes its version from there.
2. After adding a database update, raise `SchemaCheck.RequiredVersion`, run `database\New-DatabaseScript.ps1` and run the tests. One of them fails if the script for new databases does not match.
3. Build the solution in Release.
4. Run `installer\Build-Installer.ps1`. It needs Inno Setup 6 and Microsoft's `SqlLocalDB.msi`, which Visual Studio keeps on the computer. The script stops if the settings hold anything but the standard ones, or if the engine is not signed by Microsoft. The installer appears in `installer\output`.

To try the installer without administrator rights, compile `ChurchManagementSystem.iss` with `/DTestBuild`. That version has another name and identity.

An update that changes the database still has to be applied by the developer on each computer.
