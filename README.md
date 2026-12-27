<p align="center"><img src="docs/pictures/logo.png" width="110" alt="Logo: a white church on a dark blue square"></p>

# Church Management System

A Windows desktop program for the daily administration of a church: members, services, finance, assets, staff and a preschool. It works without an internet connection, and the records stay on your own computer.

![Dashboard with example data](docs/pictures/dashboard.png)

All people, amounts and records in the pictures are made up.

## What it does

| Part | Contents |
|---|---|
| **Members** | Records with photo, search and filters, statistics by group and gender |
| **Ministries** | Services, absences, baptisms, converts, deaths and teachers, with a monthly summary |
| **Finance** | Income, expenses and transfers, receipts and vouchers, budgets, recurring items, approval, reconciliation, financial years, and reports as PDF or Excel |
| **Assets** | Stock, loans, returns and damage for furniture, instruments, kitchen equipment and tools |
| **Staff** | Roles, contact details and photos |
| **Preschool** | Admissions with parents and guardians, class lists, attendance register, timetable, school reports |
| **Administration** | Users with eight roles, audit log, backup and restore, email settings |

| | |
|---|---|
| ![Finance](docs/pictures/finance.png) | ![Members](docs/pictures/members.png) |
| ![Attendance register](docs/pictures/register.png) | ![Assets](docs/pictures/assets.png) |

## Try it

You need Windows 10 or 11 (64-bit) and Visual Studio 2022 or later with the **.NET desktop development** workload, which includes SQL Server LocalDB.

1. Open `Church Management System.sln`.
2. Make sure that **Church Management System** is the startup project, and press **Start**. Visual Studio downloads the packages the first time.
3. In the Welcome window, type a church name, a user name and a password. Tick **Add made-up example records** to see every part filled in.
4. Sign in, and write down the recovery code.

The database is called `ChurchManagementDB`. To start again, close the program and delete that database in **View > SQL Server Object Explorer**, under `(localdb)\MSSQLLocalDB`. This deletes all records in it.

To make an installer for other computers, see the [installation guide](docs/DEPLOYMENT_GUIDE.md).

## How it is built

- C# with Windows Forms on .NET Framework 4.8, and SQL Server LocalDB.
- `ChurchManagementSystem.Core` holds the data access and the rules, `Church Management System` the screens, and `ChurchManagementSystem.Tests` the automated tests.
- Values reach the database only as SQL parameters. Passwords are stored as salted hashes, and the email password is encrypted by Windows for one account.
- The database itself checks the role of the person for every change and writes the audit log.
- Finance records are never overwritten or deleted. A mistake is voided or corrected, and both records stay visible.
- Database changes are numbered scripts in `database/migrations`, each with a way back in `database/undo`. The update tool makes a backup first.

Run the tests with **Test > Run All Tests**. They use their own LocalDB instance, `ChurchTests`, and made-up records only.

More: [user manual](docs/USER_MANUAL.md), [finance module](docs/FINANCE_MODULE.md), [design system](docs/UI_DESIGN_SYSTEM.md).

## Good to know

- Each computer has its own database. Several computers cannot share records.
- Amounts are shown in emalangeni (E), the currency of Eswatini.
- LocalDB files are not encrypted. Anyone who can use the same Windows account can reach them, so protect the account and the backups.

## About this project

I first wrote this program for a church and later modernised its security, database, finance module, design, tests and installer. This edition has a neutral name and logo and contains no records of any real church.

## Licence

[GNU Affero General Public License, version 3](LICENSE). Libraries of others are listed in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
