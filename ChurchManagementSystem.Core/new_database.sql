-- Made by database\New-DatabaseScript.ps1. Do not edit: add an update script and run that tool again.
GO
-- The first structure of the database. Structure only: contains no records.
-- Used by the automated tests and as the starting point for numbered migrations.
-- Do not run this against an existing church database.

CREATE TABLE dbo.[AdditionalDetails] (
    [childname] varchar(200) NOT NULL,
    [mom] varchar(200) NOT NULL,
    [dad] varchar(200) NOT NULL,
    [mmobile] varchar(100) NOT NULL,
    [dmobile] varchar(100) NOT NULL,
    [mworkmobile] varchar(100) NOT NULL,
    [dworkmobile] varchar(100) NOT NULL,
    [momaddres] varchar(250) NOT NULL,
    [dadaddres] varchar(250) NOT NULL,
    [guardname] varchar(200) NOT NULL,
    [guardnumber] varchar(100) NOT NULL,
    [guardworkno] varchar(50) NOT NULL,
    [guardaddres] varchar(250) NOT NULL,
    [OtherpeopleName] varchar(250) NOT NULL,
    [OtherpeopleNumber] varchar(100) NOT NULL
);
GO

CREATE TABLE dbo.[AddNewFurni] (
    [Barcode] int NOT NULL,
    [Asset_Name] varchar(50) NOT NULL,
    [Quantity] int NOT NULL,
    [Registered Date] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[AddNewInstru] (
    [Barcode] int NOT NULL,
    [Asset_Name] varchar(50) NOT NULL,
    [Quantity] int NOT NULL,
    [Registered Date] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[AddNewKitchen] (
    [Barcode] int NOT NULL,
    [Asset_Name] varchar(50) NOT NULL,
    [Quantity] int NOT NULL,
    [Registered Date] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[AddNewTool] (
    [Barcode] int NOT NULL,
    [Asset_Name] varchar(50) NOT NULL,
    [Quantity] int NOT NULL,
    [Registered Date] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[AECChurchServices] (
    [Service_Name] varchar(50) NULL,
    [Preacher] varchar(20) NULL,
    [Scripture] varchar(70) NULL,
    [Service_Date] varchar(16) NULL,
    [StartTime] varchar(20) NULL,
    [EndTime] varchar(20) NULL
);
GO

CREATE TABLE dbo.[Baptised] (
    [Name] varchar(50) NOT NULL,
    [Age] varchar(50) NOT NULL,
    [Postor] varchar(50) NOT NULL,
    [Vanue] varchar(50) NOT NULL,
    [Month] varchar(50) NOT NULL,
    [Day of Baptism] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[Barcodestbl] (
    [Barcode] varchar(50) NULL,
    [AssetName] varchar(50) NULL
);
GO

CREATE TABLE dbo.[BorrowedAssets] (
    [Borrowed_To] varchar(50) NOT NULL,
    [Barcode] varchar(50) NOT NULL,
    [Quantity] int NOT NULL,
    [Date] varchar(50) NOT NULL,
    [ID] varchar(20) NOT NULL,
    [Mobile_No] varchar(50) NOT NULL,
    [Telephone_No] varchar(50) NOT NULL,
    [Physical_Address] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[Category] (
    [Name] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[ChurchAbsence] (
    [Name] varchar(50) NOT NULL,
    [Number] int NOT NULL,
    [Date] varchar(50) NOT NULL,
    [Month] varchar(50) NOT NULL,
    [Address] varchar(50) NOT NULL,
    [Sunday] varchar(50) NOT NULL,
    [Reason of Absence] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[ChurchAssets] (
    [Barcode] varchar(40) NULL,
    [AssetName] varchar(40) NULL,
    [Quantity] int NULL,
    [RegisteredDate] varchar(50) NULL
);
GO

CREATE TABLE dbo.[ChurchStuff] (
    [Fullname] varchar(250) NOT NULL,
    [Gender] varchar(10) NOT NULL,
    [Age] AS ((CONVERT([int],CONVERT([char](8),getdate(),(112)))-CONVERT([char](8),[Date of Birth],(112)))/(10000)),
    [Date of Birth] date NULL,
    [Mobile] bigint NOT NULL,
    [Email] varchar(250) NOT NULL,
    [ChurchRole] varchar(250) NOT NULL,
    [Physical Address] varchar(300) NOT NULL,
    [Picture] image NOT NULL
);
GO

CREATE TABLE dbo.[ChurchTeacher] (
    [Fullname] varchar(250) NOT NULL,
    [Gender] varchar(10) NOT NULL,
    [Date_of_Birth] varchar(50) NOT NULL,
    [Mobile] bigint NOT NULL,
    [Email] varchar(250) NOT NULL,
    [Class] varchar(250) NOT NULL,
    [Physical_Address] varchar(300) NOT NULL
);
GO

CREATE TABLE dbo.[ClassAStudent] (
    [cid] int NOT NULL,
    [name] varchar(100) NOT NULL,
    [class] varchar(50) NULL,
    CONSTRAINT [PK_ClassAStudent] PRIMARY KEY CLUSTERED ([cid])
);
GO

CREATE TABLE dbo.[ClassATeacher] (
    [name] varchar(100) NOT NULL
);
GO

CREATE TABLE dbo.[ClassBStudent] (
    [cid] int NOT NULL,
    [name] varchar(100) NOT NULL,
    [class] varchar(50) NULL,
    CONSTRAINT [PK_ClassBStudent] PRIMARY KEY CLUSTERED ([cid])
);
GO

CREATE TABLE dbo.[ClassBTeacher] (
    [name] varchar(100) NOT NULL
);
GO

CREATE TABLE dbo.[Converts] (
    [Name] varchar(50) NOT NULL,
    [Age] varchar(50) NOT NULL,
    [Address] varchar(50) NOT NULL,
    [Postor] varchar(50) NOT NULL,
    [Scripture] varchar(50) NOT NULL,
    [Convert Month] varchar(50) NOT NULL,
    [Day Of Converting] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[Credentials] (
    [id] int IDENTITY(1,1) NOT NULL,
    [username] nvarchar(50) NOT NULL,
    [password] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_Credentials] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE TABLE dbo.[DamagedAssets] (
    [Barcode] varchar(50) NULL,
    [Quantity] int NULL,
    [RegisteredDate] varchar(50) NULL
);
GO

CREATE TABLE dbo.[Deaths] (
    [Name] varchar(50) NOT NULL,
    [Age] varchar(50) NOT NULL,
    [Date of Birth] varchar(50) NOT NULL,
    [Address] varchar(50) NOT NULL,
    [Month of Death] varchar(50) NOT NULL,
    [Date of Joining] varchar(50) NOT NULL,
    [Certificate ID] int NOT NULL,
    [Day of Death] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[ExpenseTbl] (
    [Name] varchar(50) NOT NULL,
    [Amount] int NULL,
    [Category] varchar(50) NOT NULL,
    [Date] date NOT NULL,
    [Date1] varchar(50) NULL,
    [Date2] varchar(50) NULL
);
GO

CREATE TABLE dbo.[FurniBorrowed] (
    [Borrow ID] int IDENTITY(1,1) NOT NULL,
    [Borrowed_To] varchar(50) NOT NULL,
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Date] varchar(50) NULL,
    [ID] varchar(50) NULL,
    [Mobile No] varchar(50) NULL,
    [Telephone] varchar(50) NULL,
    [Physical Address] varchar(100) NULL,
    [Seriel Numbers] varchar(300) NULL,
    [SysStartTime] datetime2(7) GENERATED ALWAYS AS ROW START NOT NULL,
    [SysEndTime] datetime2(7) GENERATED ALWAYS AS ROW END NOT NULL,
    CONSTRAINT [PK_FurniBorrowed] PRIMARY KEY CLUSTERED ([Borrow ID]),
    PERIOD FOR SYSTEM_TIME ([SysStartTime], [SysEndTime])
) WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.[FurnitureHistory]));
GO

CREATE TABLE dbo.[FurniCodes] (
    [Barcode] int IDENTITY(1000,2) NOT NULL,
    [Name] varchar(50) NOT NULL,
    CONSTRAINT [PK_FurniCodes] PRIMARY KEY CLUSTERED ([Barcode])
);
GO

CREATE TABLE dbo.[FurniDamaged] (
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Registered Date] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[FurniReturned] (
    [Name] varchar(50) NOT NULL,
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Returned Date] varchar(50) NOT NULL,
    [Missing SrlNumber] varchar(300) NULL
);
GO

CREATE TABLE dbo.[Guest] (
    [name] varchar(140) NOT NULL,
    [temperature] varchar(20) NOT NULL,
    [Date1] varchar(30) NOT NULL,
    [cellnumber] varchar(90) NOT NULL
);
GO

CREATE TABLE dbo.[IncomeTbl] (
    [Name] varchar(50) NOT NULL,
    [Amount] int NULL,
    [Category] varchar(50) NOT NULL,
    [Date] date NOT NULL,
    [Date1] varchar(50) NULL,
    [Date2] varchar(50) NULL,
    [Surplus] varchar(50) NULL
);
GO

CREATE TABLE dbo.[InstruBorrowed] (
    [Borrow ID] int IDENTITY(1,1) NOT NULL,
    [Borrowed_To] varchar(50) NOT NULL,
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Date] varchar(50) NULL,
    [ID] varchar(50) NULL,
    [Mobile No] varchar(50) NULL,
    [Telephone] varchar(50) NULL,
    [Physical Address] varchar(100) NULL,
    [Seriel Numbers] varchar(300) NULL,
    [SysStartTime] datetime2(7) GENERATED ALWAYS AS ROW START NOT NULL,
    [SysEndTime] datetime2(7) GENERATED ALWAYS AS ROW END NOT NULL,
    CONSTRAINT [PK_InstruBorrowed] PRIMARY KEY CLUSTERED ([Borrow ID]),
    PERIOD FOR SYSTEM_TIME ([SysStartTime], [SysEndTime])
) WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.[InstruHistory]));
GO

CREATE TABLE dbo.[InstruCodes] (
    [Barcode] int IDENTITY(1000,2) NOT NULL,
    [Name] varchar(50) NOT NULL,
    CONSTRAINT [PK_InstruCodes] PRIMARY KEY CLUSTERED ([Barcode])
);
GO

CREATE TABLE dbo.[InstruDamaged] (
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Registered Date] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[InstruReturned] (
    [Name] varchar(50) NOT NULL,
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Returned Date] varchar(50) NOT NULL,
    [Missing SrlNumber] varchar(300) NULL
);
GO

CREATE TABLE dbo.[JuniorTeacher] (
    [fname] varchar(250) NOT NULL,
    [gender] varchar(10) NOT NULL,
    [dob] varchar(50) NOT NULL,
    [mobile] bigint NOT NULL,
    [email] varchar(250) NOT NULL,
    [class] varchar(250) NOT NULL,
    [address] varchar(300) NOT NULL
);
GO

CREATE TABLE dbo.[KitchenBorrowed] (
    [Borrow ID] int IDENTITY(1,1) NOT NULL,
    [Borrowed_To] varchar(50) NOT NULL,
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Date] varchar(50) NULL,
    [ID] varchar(50) NULL,
    [Mobile No] varchar(50) NULL,
    [Telephone] varchar(50) NULL,
    [Physical Address] varchar(100) NULL,
    [Seriel Numbers] varchar(300) NULL,
    [SysStartTime] datetime2(7) GENERATED ALWAYS AS ROW START NOT NULL,
    [SysEndTime] datetime2(7) GENERATED ALWAYS AS ROW END NOT NULL,
    CONSTRAINT [PK_KitchenBorrowed] PRIMARY KEY CLUSTERED ([Borrow ID]),
    PERIOD FOR SYSTEM_TIME ([SysStartTime], [SysEndTime])
) WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.[KitchenHistory]));
GO

CREATE TABLE dbo.[KitchenCodes] (
    [Barcode] int IDENTITY(1000,2) NOT NULL,
    [Name] varchar(50) NOT NULL,
    CONSTRAINT [PK_KitchenCodes] PRIMARY KEY CLUSTERED ([Barcode])
);
GO

CREATE TABLE dbo.[KitchenDamaged] (
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Registered Date] varchar(50) NOT NULL,
    [Damaged SrlNo] varchar(100) NULL
);
GO

CREATE TABLE dbo.[KitchenDamagedAssets] (
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Registered Date] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[KitchenReturned] (
    [Name] varchar(50) NOT NULL,
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Returned Date] varchar(50) NOT NULL,
    [Missing SrlNumber] varchar(100) NULL
);
GO

CREATE TABLE dbo.[Login] (
    [username] nvarchar(50) NOT NULL,
    [password] nvarchar(50) NOT NULL,
    [password2] nvarchar(50) NULL
);
GO

CREATE TABLE dbo.[NewAdmissions] (
    [Fullname] varchar(250) NOT NULL,
    [Picture] image NOT NULL,
    [Age] AS ((CONVERT([int],CONVERT([char](8),getdate(),(112)))-CONVERT([char](8),[Date_of_Birth],(112)))/(10000)),
    [Gender] varchar(10) NOT NULL,
    [Date_of_Birth] date NOT NULL,
    [Medical] varchar(150) NOT NULL,
    [Nationality] varchar(30) NOT NULL,
    [Date_of_Admission] varchar(150) NOT NULL,
    [Physical_Address] varchar(250) NOT NULL,
    [Child_ID] varchar(50) NULL
);
GO

CREATE TABLE dbo.[NewMembers] (
    [Fullname] varchar(25) NULL,
    [Image] image NULL,
    [Gender] varchar(10) NULL,
    [Date_of_Birth] date NULL,
    [Date_of_Joining] varchar(50) NULL,
    [Mobile] int NULL,
    [Email] varchar(50) NULL,
    [Stage] varchar(30) NULL,
    [Marital] varchar(20) NULL,
    [Physical_Address] varchar(250) NULL,
    [Age] AS ((CONVERT([int],CONVERT([char](8),getdate(),(112)))-CONVERT([char](8),[Date_of_Birth],(112)))/(10000))
);
GO

CREATE TABLE dbo.[PreSchoolSubjects] (
    [Subject_Names] varchar(50) NULL
);
GO

CREATE TABLE dbo.[PreSchoolTeacher] (
    [Fullname] varchar(250) NOT NULL,
    [Gender] varchar(10) NOT NULL,
    [Age] AS ((CONVERT([int],CONVERT([char](8),getdate(),(112)))-CONVERT([char](8),[Date_of_Birth],(112)))/(10000)),
    [Date_of_Birth] date NULL,
    [Mobile] bigint NOT NULL,
    [Email] varchar(250) NULL,
    [Subjects] varchar(250) NULL,
    [Physical_Address] varchar(300) NULL,
    [National_Id] int NULL
);
GO

CREATE TABLE dbo.[PreTimeTable] (
    [classroom] varchar(10) NOT NULL,
    [classteacher] varchar(80) NOT NULL,
    [time1] varchar(190) NOT NULL,
    [time2] varchar(190) NOT NULL,
    [time3] varchar(190) NOT NULL,
    [time4] varchar(190) NOT NULL,
    [time11] varchar(190) NOT NULL,
    [time12] varchar(190) NOT NULL,
    [time13] varchar(190) NOT NULL,
    [time14] varchar(190) NOT NULL,
    [time21] varchar(190) NOT NULL,
    [time22] varchar(190) NOT NULL,
    [time23] varchar(190) NOT NULL,
    [time24] varchar(190) NOT NULL,
    [time31] varchar(190) NOT NULL,
    [time32] varchar(190) NOT NULL,
    [time33] varchar(190) NOT NULL,
    [time34] varchar(190) NOT NULL,
    [time41] varchar(190) NOT NULL,
    [time42] varchar(190) NOT NULL,
    [time43] varchar(190) NOT NULL,
    [time44] varchar(190) NOT NULL
);
GO

CREATE TABLE dbo.[Register] (
    [class] varchar(15) NOT NULL,
    [name] varchar(100) NULL,
    [weekstart] varchar(30) NOT NULL,
    [monday] varchar(10) NOT NULL,
    [tuesday] varchar(10) NOT NULL,
    [wednesday] varchar(10) NOT NULL,
    [thursday] varchar(10) NOT NULL,
    [friday] varchar(10) NOT NULL,
    [weekend] varchar(30) NOT NULL,
    [present] int NOT NULL,
    [absent1] int NOT NULL
);
GO

CREATE TABLE dbo.[Returned_Assets] (
    [Name] varchar(50) NOT NULL,
    [Barcode] varchar(50) NOT NULL,
    [Quantity] varchar(50) NOT NULL,
    [ReturnedDate] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[Schooldays] (
    [Class_ID] int NOT NULL,
    [Name] varchar(50) NOT NULL,
    [Class] varchar(50) NOT NULL,
    [Mon] varchar(50) NULL,
    [Tue] varchar(50) NULL,
    [Wed] varchar(50) NULL,
    [Thur] varchar(50) NULL,
    [Fri] varchar(50) NULL,
    [Week Start] varchar(50) NULL,
    [Week End] varchar(50) NULL,
    CONSTRAINT [PK_Schooldays] PRIMARY KEY CLUSTERED ([Class_ID])
);
GO

CREATE TABLE dbo.[SchooldaysA] (
    [Class_ID] int NOT NULL,
    [Name] varchar(50) NOT NULL,
    [Class] varchar(50) NOT NULL,
    [Mon] varchar(50) NULL,
    [Tue] varchar(50) NULL,
    [Wed] varchar(50) NULL,
    [Thur] varchar(50) NULL,
    [Fri] varchar(50) NULL,
    [Week Start] varchar(50) NULL,
    [Week End] varchar(50) NULL,
    CONSTRAINT [PK_SchooldaysA] PRIMARY KEY CLUSTERED ([Class_ID])
);
GO

CREATE TABLE dbo.[Sunday1] (
    [Name] varchar(140) NOT NULL,
    [Temperature] varchar(20) NOT NULL,
    [Date] varchar(30) NOT NULL
);
GO

CREATE TABLE dbo.[Sunday2] (
    [Name] varchar(140) NOT NULL,
    [Temperature] varchar(20) NOT NULL,
    [Date] varchar(30) NOT NULL
);
GO

CREATE TABLE dbo.[Sunday3] (
    [Name] varchar(140) NOT NULL,
    [Temperature] varchar(20) NOT NULL,
    [Date] varchar(30) NOT NULL
);
GO

CREATE TABLE dbo.[Sunday4] (
    [Name] varchar(140) NOT NULL,
    [Temperature] varchar(20) NOT NULL,
    [Date] varchar(30) NOT NULL
);
GO

CREATE TABLE dbo.[Sunday5] (
    [Name] nvarchar(50) NOT NULL,
    [Temperature] varchar(50) NOT NULL,
    [Date] nvarchar(30) NOT NULL
);
GO

CREATE TABLE dbo.[ToolBorrowed] (
    [Borrow ID] int IDENTITY(1,1) NOT NULL,
    [Borrowed_To] varchar(50) NOT NULL,
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Date] varchar(50) NULL,
    [ID] varchar(50) NULL,
    [Mobile No] varchar(50) NULL,
    [Telephone] varchar(50) NULL,
    [Physical Address] varchar(100) NULL,
    [Seriel Numbers] varchar(300) NULL,
    [SysStartTime] datetime2(7) GENERATED ALWAYS AS ROW START NOT NULL,
    [SysEndTime] datetime2(7) GENERATED ALWAYS AS ROW END NOT NULL,
    CONSTRAINT [PK_ToolBorrowed] PRIMARY KEY CLUSTERED ([Borrow ID]),
    PERIOD FOR SYSTEM_TIME ([SysStartTime], [SysEndTime])
) WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.[ToolHistory]));
GO

CREATE TABLE dbo.[ToolCodes] (
    [Barcode] int IDENTITY(1000,2) NOT NULL,
    [Name] varchar(50) NOT NULL,
    CONSTRAINT [PK_ToolCodes] PRIMARY KEY CLUSTERED ([Barcode])
);
GO

CREATE TABLE dbo.[ToolDamaged] (
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Registered Date] varchar(50) NOT NULL
);
GO

CREATE TABLE dbo.[ToolReturned] (
    [Name] varchar(50) NOT NULL,
    [Barcode] int NOT NULL,
    [Quantity] int NOT NULL,
    [Returned Date] varchar(50) NOT NULL,
    [Missing SrlNumber] varchar(100) NULL
);
GO
GO
SET XACT_ABORT ON
GO
CREATE TABLE dbo.SchemaVersions (Version int NOT NULL CONSTRAINT PK_SchemaVersions PRIMARY KEY, Name varchar(100) NOT NULL, AppliedAt datetime2(0) NOT NULL DEFAULT SYSDATETIME())
GO
-- Amounts become decimal so that cents are kept. Existing whole amounts keep their value.
ALTER TABLE dbo.IncomeTbl ALTER COLUMN Amount decimal(18, 2) NOT NULL;
ALTER TABLE dbo.ExpenseTbl ALTER COLUMN Amount decimal(18, 2) NOT NULL;
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (1, '001_money_with_cents')
GO
-- Service_Date was text in the form yyyy/mm/dd. It becomes a real date.
IF EXISTS (SELECT 1 FROM dbo.AECChurchServices
           WHERE Service_Date IS NOT NULL
             AND (TRY_CONVERT(date, Service_Date, 111) IS NULL
                  OR CONVERT(varchar(10), TRY_CONVERT(date, Service_Date, 111), 111) <> Service_Date))
    THROW 50002, 'A church service has a date that is not in the form yyyy/mm/dd. Correct it first.', 1;
GO
SET DATEFORMAT ymd;
ALTER TABLE dbo.AECChurchServices ALTER COLUMN Service_Date date NULL;
ALTER TABLE dbo.AECChurchServices ALTER COLUMN Preacher varchar(50) NULL;
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (2, '002_service_dates')
GO
-- The damaged-item screens already ask for a serial number. Only the kitchen table could store it.
ALTER TABLE dbo.FurniDamaged ADD [Damaged SrlNo] varchar(100) NULL;
ALTER TABLE dbo.InstruDamaged ADD [Damaged SrlNo] varchar(100) NULL;
ALTER TABLE dbo.ToolDamaged ADD [Damaged SrlNo] varchar(100) NULL;
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (3, '003_damaged_serial_numbers')
GO
-- 50 characters matches every table that copies a member's name.
ALTER TABLE dbo.NewMembers ALTER COLUMN Fullname varchar(50) NULL;
-- These records copy the member's address, which can be 250 characters long.
ALTER TABLE dbo.Deaths ALTER COLUMN Address varchar(250) NOT NULL;
ALTER TABLE dbo.Converts ALTER COLUMN Address varchar(250) NOT NULL;
ALTER TABLE dbo.ChurchAbsence ALTER COLUMN Address varchar(250) NOT NULL;
-- Phone numbers become text, so that a leading 0 or + and country codes are kept.
ALTER TABLE dbo.NewMembers ALTER COLUMN Mobile varchar(20) NULL;
ALTER TABLE dbo.ChurchAbsence ALTER COLUMN Number varchar(20) NOT NULL;
ALTER TABLE dbo.ChurchStuff ALTER COLUMN Mobile varchar(20) NOT NULL;
ALTER TABLE dbo.ChurchTeacher ALTER COLUMN Mobile varchar(20) NOT NULL;
ALTER TABLE dbo.PreSchoolTeacher ALTER COLUMN Mobile varchar(20) NOT NULL;
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (4, '004_names_and_phones')
GO
-- Gives each main record a permanent number, so that two people with the same name can be told apart.
-- The new columns go last because existing screens read columns by position.
ALTER TABLE dbo.IncomeTbl ADD IncomeID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_IncomeTbl PRIMARY KEY CLUSTERED;
ALTER TABLE dbo.ExpenseTbl ADD ExpenseID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ExpenseTbl PRIMARY KEY CLUSTERED;
ALTER TABLE dbo.NewMembers ADD MemberID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_NewMembers PRIMARY KEY CLUSTERED;
ALTER TABLE dbo.ChurchStuff ADD StaffID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ChurchStuff PRIMARY KEY CLUSTERED;
ALTER TABLE dbo.ChurchTeacher ADD TeacherID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ChurchTeacher PRIMARY KEY CLUSTERED;
ALTER TABLE dbo.NewAdmissions ADD AdmissionID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_NewAdmissions PRIMARY KEY CLUSTERED;
ALTER TABLE dbo.PreSchoolTeacher ADD PreSchoolTeacherID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PreSchoolTeacher PRIMARY KEY CLUSTERED;
ALTER TABLE dbo.AECChurchServices ADD ServiceID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_AECChurchServices PRIMARY KEY CLUSTERED;
-- The screens already refuse duplicates of these. The database now guarantees it.
CREATE UNIQUE INDEX UX_Login_username ON dbo.Login (username);
CREATE UNIQUE INDEX UX_Category_Name ON dbo.Category (Name);
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (5, '005_record_numbers')
GO
-- Named users, eight roles, permission checks on every change, and an audit log.
-- Levels: 0 none, 1 view, 2 add and change, 3 delete.
CREATE TABLE dbo.Roles (Name varchar(40) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY);
CREATE TABLE dbo.RolePermissions (
    Role varchar(40) NOT NULL CONSTRAINT FK_RolePermissions_Roles REFERENCES dbo.Roles (Name),
    Area varchar(30) NOT NULL,
    Level tinyint NOT NULL CONSTRAINT CK_RolePermissions_Level CHECK (Level BETWEEN 0 AND 3),
    CONSTRAINT PK_RolePermissions PRIMARY KEY (Role, Area));
CREATE TABLE dbo.Users (
    UserID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Username nvarchar(50) NOT NULL CONSTRAINT UX_Users_Username UNIQUE,
    PasswordHash varchar(200) NOT NULL,
    RecoveryHash varchar(200) NULL,
    Role varchar(40) NOT NULL CONSTRAINT FK_Users_Roles REFERENCES dbo.Roles (Name),
    IsActive bit NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
    MustChangePassword bit NOT NULL CONSTRAINT DF_Users_MustChange DEFAULT 1,
    FailedAttempts int NOT NULL CONSTRAINT DF_Users_Failed DEFAULT 0,
    LockedUntilUtc datetime2(0) NULL,
    LastSignIn datetime2(0) NULL,
    CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_Users_Created DEFAULT SYSDATETIME());
CREATE TABLE dbo.AuditLog (
    AuditID bigint IDENTITY(1, 1) NOT NULL CONSTRAINT PK_AuditLog PRIMARY KEY,
    At datetime2(0) NOT NULL CONSTRAINT DF_AuditLog_At DEFAULT SYSDATETIME(),
    Username nvarchar(200) NOT NULL,
    Action varchar(30) NOT NULL,
    TableName varchar(128) NULL,
    RecordCount int NULL,
    Details nvarchar(1000) NULL,
    OldValues nvarchar(max) NULL,
    NewValues nvarchar(max) NULL);
CREATE INDEX IX_AuditLog_At ON dbo.AuditLog (At);
-- Which area of the program each table belongs to, and which columns the log must not copy.
CREATE TABLE dbo.TableAreas (
    TableName varchar(128) NOT NULL CONSTRAINT PK_TableAreas PRIMARY KEY,
    Area varchar(30) NOT NULL,
    PrivateColumns varchar(200) NOT NULL CONSTRAINT DF_TableAreas_Private DEFAULT '');
GO
INSERT INTO dbo.Roles (Name) VALUES
    ('System Administrator'), ('Church Administrator'), ('Church Secretary'), ('Finance Officer'),
    ('Asset Manager'), ('Preschool Administrator'), ('Teacher'), ('Read-only User');
INSERT INTO dbo.RolePermissions (Role, Area, Level)
SELECT r.Role, a.Area, CONVERT(tinyint, SUBSTRING(r.Levels, a.Position, 1))
FROM (VALUES
    --                            Members, Ministries, Finance, Assets, Staff, PreschoolRecords, PreschoolClasses, Health, Users, Audit, Backup
    ('System Administrator',    '33333333333'),
    ('Church Administrator',    '33133013010'),
    ('Church Secretary',        '22011002000'),
    ('Finance Officer',         '00200000000'),
    ('Asset Manager',           '00030000000'),
    ('Preschool Administrator', '00000330000'),
    ('Teacher',                 '00000020000'),
    ('Read-only User',          '11011000000')) r (Role, Levels)
CROSS JOIN (VALUES ('Members', 1), ('Ministries', 2), ('Finance', 3), ('Assets', 4), ('Staff', 5), ('PreschoolRecords', 6),
    ('PreschoolClasses', 7), ('Health', 8), ('Users', 9), ('Audit', 10), ('Backup', 11)) a (Area, Position);
INSERT INTO dbo.TableAreas (TableName, Area, PrivateColumns) VALUES
    ('NewMembers', 'Members', 'Image'),
    ('AECChurchServices', 'Ministries', ''), ('Baptised', 'Ministries', ''), ('Converts', 'Ministries', ''), ('Deaths', 'Ministries', ''),
    ('ChurchAbsence', 'Ministries', ''), ('ChurchTeacher', 'Ministries', ''), ('JuniorTeacher', 'Ministries', ''),
    ('IncomeTbl', 'Finance', ''), ('ExpenseTbl', 'Finance', ''), ('Category', 'Finance', ''),
    ('AddNewFurni', 'Assets', ''), ('AddNewInstru', 'Assets', ''), ('AddNewKitchen', 'Assets', ''), ('AddNewTool', 'Assets', ''),
    ('FurniCodes', 'Assets', ''), ('InstruCodes', 'Assets', ''), ('KitchenCodes', 'Assets', ''), ('ToolCodes', 'Assets', ''),
    ('FurniBorrowed', 'Assets', ''), ('InstruBorrowed', 'Assets', ''), ('KitchenBorrowed', 'Assets', ''), ('ToolBorrowed', 'Assets', ''),
    ('FurniReturned', 'Assets', ''), ('InstruReturned', 'Assets', ''), ('KitchenReturned', 'Assets', ''), ('ToolReturned', 'Assets', ''),
    ('FurniDamaged', 'Assets', ''), ('InstruDamaged', 'Assets', ''), ('KitchenDamaged', 'Assets', ''), ('ToolDamaged', 'Assets', ''),
    ('ChurchAssets', 'Assets', ''), ('Barcodestbl', 'Assets', ''), ('BorrowedAssets', 'Assets', ''), ('DamagedAssets', 'Assets', ''),
    ('Returned_Assets', 'Assets', ''), ('KitchenDamagedAssets', 'Assets', ''),
    ('ChurchStuff', 'Staff', 'Picture'),
    ('NewAdmissions', 'PreschoolRecords', 'Picture,Medical'), ('AdditionalDetails', 'PreschoolRecords', ''), ('PreSchoolTeacher', 'PreschoolRecords', 'National_Id'),
    ('ClassAStudent', 'PreschoolClasses', ''), ('ClassBStudent', 'PreschoolClasses', ''), ('ClassATeacher', 'PreschoolClasses', ''), ('ClassBTeacher', 'PreschoolClasses', ''),
    ('Register', 'PreschoolClasses', ''), ('Schooldays', 'PreschoolClasses', ''), ('SchooldaysA', 'PreschoolClasses', ''),
    ('PreSchoolSubjects', 'PreschoolClasses', ''), ('PreTimeTable', 'PreschoolClasses', ''),
    ('Guest', 'Health', 'temperature'), ('Sunday1', 'Health', 'Temperature'), ('Sunday2', 'Health', 'Temperature'), ('Sunday3', 'Health', 'Temperature'),
    ('Sunday4', 'Health', 'Temperature'), ('Sunday5', 'Health', 'Temperature'),
    ('Credentials', 'Users', 'password'), -- No role has access to the area System, so the program can never change what the roles mean.
    ('Roles', 'System', ''), ('RolePermissions', 'System', ''), ('TableAreas', 'System', '');
GO
-- The program connects with this application name and passes the signed-in user as the workstation name.
CREATE FUNCTION dbo.IsChurchProgram() RETURNS bit AS
BEGIN
    RETURN CASE WHEN APP_NAME() = 'ChurchManagementSystem' THEN 1 ELSE 0 END;
END;
GO
CREATE FUNCTION dbo.AuditUser() RETURNS nvarchar(200) AS
BEGIN
    RETURN CASE WHEN dbo.IsChurchProgram() = 1 THEN ISNULL(NULLIF(HOST_NAME(), ''), '(not signed in)')
                ELSE LEFT(ORIGINAL_LOGIN(), 170) + ' (outside the program)' END;
END;
GO
CREATE FUNCTION dbo.UserLevel(@Area varchar(30)) RETURNS tinyint AS
BEGIN
    RETURN ISNULL((SELECT p.Level FROM dbo.Users u JOIN dbo.RolePermissions p ON p.Role = u.Role
                   WHERE u.Username = HOST_NAME() AND u.IsActive = 1 AND p.Area = @Area), 0);
END;
GO
-- Refuses a change that the signed-in user's role does not allow. Maintenance outside the program is allowed, and logged.
CREATE PROCEDURE dbo.CheckAccess @Area varchar(30), @Level tinyint AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.IsChurchProgram() = 1 AND dbo.UserLevel(@Area) < @Level
    BEGIN
        DECLARE @message nvarchar(200) = N'Your role does not allow you to ' + CASE @Level WHEN 3 THEN N'delete' ELSE N'change' END + N' these records. Nothing was saved.';
        THROW 50100, @message, 1;
    END;
END;
GO
-- Creates or refreshes the trigger of every table in TableAreas. Run it again whenever a later script changes a table.
CREATE PROCEDURE dbo.RefreshAuditTriggers AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @table varchar(128), @area varchar(30), @private varchar(200), @columns nvarchar(max), @notes nvarchar(max), @sql nvarchar(max);
    DECLARE tables CURSOR LOCAL STATIC FOR
        SELECT a.TableName, a.Area, ',' + a.PrivateColumns + ',' FROM dbo.TableAreas a WHERE OBJECT_ID('dbo.' + QUOTENAME(a.TableName), 'U') IS NOT NULL;
    OPEN tables;
    FETCH NEXT FROM tables INTO @table, @area, @private;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SELECT @columns = NULL, @notes = N'';
        SELECT @columns = ISNULL(@columns + N', ', N'') + QUOTENAME(name)
        FROM sys.columns
        WHERE object_id = OBJECT_ID('dbo.' + QUOTENAME(@table)) AND is_computed = 0 AND generated_always_type = 0
          AND CHARINDEX(',' + name + ',', @private) = 0
        ORDER BY column_id;
        SELECT @notes += N'
    IF @new > 0 AND @old > 0 AND UPDATE(' + QUOTENAME(name) + N') SET @note = ISNULL(@note + N'', '', N''Private value changed: '') + N''' + REPLACE(name, '''', '''''') + N''';'
        FROM sys.columns
        WHERE object_id = OBJECT_ID('dbo.' + QUOTENAME(@table)) AND CHARINDEX(',' + name + ',', @private) > 0
        ORDER BY column_id;
        SET @sql = N'CREATE TRIGGER dbo.' + QUOTENAME('TR_Audit_' + @table) + N' ON dbo.' + QUOTENAME(@table) + N' AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @new int = (SELECT COUNT(*) FROM inserted), @old int = (SELECT COUNT(*) FROM deleted), @note nvarchar(1000);
    IF @new = 0 AND @old = 0 RETURN;
    DECLARE @level tinyint = CASE WHEN @new = 0 THEN 3 ELSE 2 END;
    EXEC dbo.CheckAccess ''' + @area + N''', @level;' + @notes + N'
    INSERT INTO dbo.AuditLog (Username, Action, TableName, RecordCount, Details, OldValues, NewValues)
    SELECT dbo.AuditUser(), CASE WHEN @old = 0 THEN ''Added'' WHEN @new = 0 THEN ''Deleted'' ELSE ''Changed'' END, ''' + @table + N''',
        CASE WHEN @new = 0 THEN @old ELSE @new END, @note,
        (SELECT ' + @columns + N' FROM deleted FOR JSON PATH), (SELECT ' + @columns + N' FROM inserted FOR JSON PATH);
END;';
        IF OBJECT_ID('dbo.' + QUOTENAME('TR_Audit_' + @table), 'TR') IS NOT NULL SET @sql = STUFF(@sql, 1, 6, N'ALTER');
        EXEC sys.sp_executesql @sql;
        FETCH NEXT FROM tables INTO @table, @area, @private;
    END;
    CLOSE tables;
    DEALLOCATE tables;
END;
GO
EXEC dbo.RefreshAuditTriggers;
GO
-- For events that are not a change to a table, such as signing in.
CREATE PROCEDURE dbo.WriteAudit @Action varchar(30), @Details nvarchar(1000) AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.AuditLog (Username, Action, Details) VALUES (dbo.AuditUser(), @Action, @Details);
END;
GO
CREATE TRIGGER dbo.TR_AuditLog_AppendOnly ON dbo.AuditLog INSTEAD OF UPDATE, DELETE AS
    THROW 50101, 'The audit log cannot be changed or deleted.', 1;
GO
-- Password values are never copied to the log.
CREATE TRIGGER dbo.TR_Audit_Users ON dbo.Users AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @accounts bit = 0, @secrets bit = 0;
    IF EXISTS (SELECT 1 FROM inserted i FULL JOIN deleted d ON d.UserID = i.UserID
               WHERE i.UserID IS NULL OR d.UserID IS NULL OR i.Role <> d.Role OR i.IsActive <> d.IsActive
                  OR (i.Username <> d.Username COLLATE Latin1_General_BIN2 AND d.Username <> HOST_NAME())) SET @accounts = 1;
    IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.UserID = i.UserID
               WHERE i.PasswordHash <> d.PasswordHash COLLATE Latin1_General_BIN2 OR ISNULL(i.RecoveryHash, '') <> ISNULL(d.RecoveryHash, '') COLLATE Latin1_General_BIN2) SET @secrets = 1;
    -- The rows are already changed here, so use the role the person had before. Otherwise people could promote themselves.
    DECLARE @allowed bit = 1;
    IF dbo.IsChurchProgram() = 1 AND NOT EXISTS (
        SELECT 1 FROM (SELECT Username, Role, IsActive FROM deleted
                       UNION ALL SELECT Username, Role, IsActive FROM dbo.Users WHERE UserID NOT IN (SELECT UserID FROM inserted)) b
        JOIN dbo.RolePermissions p ON p.Role = b.Role
        WHERE b.Username = HOST_NAME() AND b.IsActive = 1 AND p.Area = 'Users' AND p.Level >= 2) SET @allowed = 0;
    IF @accounts = 1 AND @allowed = 0
        THROW 50100, 'Your role does not allow you to change these records. Nothing was saved.', 1;
    -- People may change their own password. Before sign-in, the program has already checked a recovery code.
    IF @secrets = 1 AND @allowed = 0 AND ISNULL(HOST_NAME(), '') <> '(not signed in)' AND EXISTS (SELECT 1 FROM inserted WHERE Username <> HOST_NAME())
       AND NOT EXISTS (SELECT 1 FROM deleted WHERE Username = HOST_NAME())
        THROW 50100, 'Your role does not allow you to change these records. Nothing was saved.', 1;
    IF EXISTS (SELECT 1 FROM deleted) AND NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Role = 'System Administrator' AND IsActive = 1)
        THROW 50102, 'There must always be at least one active System Administrator.', 1;
    INSERT INTO dbo.AuditLog (Username, Action, TableName, RecordCount, Details, OldValues, NewValues)
    SELECT dbo.AuditUser(), CASE WHEN d.UserID IS NULL THEN 'Added' WHEN i.UserID IS NULL THEN 'Deleted' ELSE 'Changed' END, 'Users', 1,
        CASE WHEN i.PasswordHash <> d.PasswordHash COLLATE Latin1_General_BIN2 THEN 'Password changed'
             WHEN ISNULL(i.RecoveryHash, '') <> ISNULL(d.RecoveryHash, '') COLLATE Latin1_General_BIN2 THEN 'Recovery code changed' END,
        (SELECT d.Username, d.Role, d.IsActive WHERE d.UserID IS NOT NULL FOR JSON PATH),
        (SELECT i.Username, i.Role, i.IsActive WHERE i.UserID IS NOT NULL FOR JSON PATH)
    FROM inserted i FULL JOIN deleted d ON d.UserID = i.UserID
    WHERE i.UserID IS NULL OR d.UserID IS NULL OR i.Role <> d.Role OR i.IsActive <> d.IsActive
       OR i.Username <> d.Username COLLATE Latin1_General_BIN2 OR i.PasswordHash <> d.PasswordHash COLLATE Latin1_General_BIN2
       OR ISNULL(i.RecoveryHash, '') <> ISNULL(d.RecoveryHash, '') COLLATE Latin1_General_BIN2;
END;
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (6, '006_users_roles_audit')
GO
DROP TABLE dbo.Login
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (7, '007_protect_passwords')
GO
DROP TABLE dbo.Sunday1
GO
DROP TABLE dbo.Sunday2
GO
DROP TABLE dbo.Sunday3
GO
DROP TABLE dbo.Sunday4
GO
DROP TABLE dbo.Sunday5
GO
DROP TABLE dbo.Guest
GO
DELETE FROM dbo.TableAreas WHERE Area = 'Health'
GO
DELETE FROM dbo.RolePermissions WHERE Area = 'Health'
GO
EXEC dbo.WriteAudit 'Removed', N'COVID-19 and visitor tables: 0 record(s)'
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (8, '008_remove_covid')
GO
CREATE TABLE dbo.AssetCategories (
    CategoryID int NOT NULL CONSTRAINT PK_AssetCategories PRIMARY KEY,
    Name nvarchar(50) NOT NULL CONSTRAINT UX_AssetCategories_Name UNIQUE,
    NextCode int NOT NULL,
    MobileRequired bit NOT NULL,          -- When lending.
    MissingSerialsRequired bit NOT NULL); -- When an item comes back.
CREATE TABLE dbo.Assets (
    AssetID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Assets PRIMARY KEY,
    CategoryID int NOT NULL CONSTRAINT FK_Assets_Categories REFERENCES dbo.AssetCategories (CategoryID),
    Code int NOT NULL,
    Name nvarchar(100) NOT NULL,
    Quantity int NULL CONSTRAINT CK_Assets_Quantity CHECK (Quantity >= 0), -- Available now. Empty until stock is added.
    RegisteredDate date NULL,
    CONSTRAINT UX_Assets_Code UNIQUE (CategoryID, Code),
    CONSTRAINT UX_Assets_Name UNIQUE (CategoryID, Name));
CREATE TABLE dbo.AssetLoans (
    LoanID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_AssetLoans PRIMARY KEY,
    AssetID int NOT NULL CONSTRAINT FK_AssetLoans_Assets REFERENCES dbo.Assets (AssetID),
    BorrowedTo nvarchar(100) NOT NULL,
    Quantity int NOT NULL CONSTRAINT CK_AssetLoans_Quantity CHECK (Quantity >= 0), -- Still out.
    LoanDate date NULL,
    IdNumber nvarchar(50) NULL,
    Mobile nvarchar(50) NULL,
    Telephone nvarchar(50) NULL,
    Address nvarchar(250) NULL,
    SerialNumbers nvarchar(300) NULL,
    OldNumber int NULL, -- The number this loan had in its old category table.
    SysStartTime datetime2 NOT NULL,
    SysEndTime datetime2 NOT NULL);
CREATE INDEX IX_AssetLoans_Asset ON dbo.AssetLoans (AssetID, BorrowedTo);
CREATE TABLE dbo.AssetLoanHistory (
    LoanID int NOT NULL, AssetID int NOT NULL, BorrowedTo nvarchar(100) NOT NULL, Quantity int NOT NULL, LoanDate date NULL,
    IdNumber nvarchar(50) NULL, Mobile nvarchar(50) NULL, Telephone nvarchar(50) NULL, Address nvarchar(250) NULL,
    SerialNumbers nvarchar(300) NULL, OldNumber int NULL, SysStartTime datetime2 NOT NULL, SysEndTime datetime2 NOT NULL);
CREATE TABLE dbo.AssetReturns (
    ReturnID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_AssetReturns PRIMARY KEY,
    AssetID int NOT NULL CONSTRAINT FK_AssetReturns_Assets REFERENCES dbo.Assets (AssetID),
    ReturnedBy nvarchar(100) NOT NULL,
    Quantity int NOT NULL CONSTRAINT CK_AssetReturns_Quantity CHECK (Quantity >= 0),
    ReturnDate date NOT NULL,
    MissingSerials nvarchar(300) NULL);
CREATE INDEX IX_AssetReturns_Asset ON dbo.AssetReturns (AssetID, ReturnedBy);
CREATE TABLE dbo.AssetDamage (
    DamageID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_AssetDamage PRIMARY KEY,
    AssetID int NOT NULL CONSTRAINT FK_AssetDamage_Assets REFERENCES dbo.Assets (AssetID),
    Quantity int NOT NULL CONSTRAINT CK_AssetDamage_Quantity CHECK (Quantity >= 0),
    DamageDate date NOT NULL,
    DamagedSerials nvarchar(100) NULL);
CREATE INDEX IX_AssetDamage_Asset ON dbo.AssetDamage (AssetID);
CREATE TABLE #loans (LoanID int IDENTITY(1, 1) PRIMARY KEY, CategoryID int NOT NULL, OldNumber int NOT NULL);
GO
INSERT INTO dbo.AssetCategories (CategoryID, Name, NextCode, MobileRequired, MissingSerialsRequired)
SELECT 1, N'Furniture', ISNULL(CONVERT(int, last_value), 0) + 1, 1, 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.FurniCodes');
INSERT INTO dbo.Assets (CategoryID, Code, Name, Quantity, RegisteredDate)
SELECT 1, c.Barcode, c.Name, s.Quantity, CONVERT(date, s.[Registered Date], 23) FROM dbo.FurniCodes c LEFT JOIN dbo.AddNewFurni s ON s.Barcode = c.Barcode ORDER BY c.Barcode;
INSERT INTO #loans (CategoryID, OldNumber)
SELECT 1, x.Number FROM (SELECT [Borrow ID] FROM dbo.FurniBorrowed UNION SELECT [Borrow ID] FROM dbo.FurnitureHistory) x (Number) ORDER BY x.Number;
SET IDENTITY_INSERT dbo.AssetLoans ON;
INSERT INTO dbo.AssetLoans (LoanID, AssetID, BorrowedTo, Quantity, LoanDate, IdNumber, Mobile, Telephone, Address, SerialNumbers, OldNumber, SysStartTime, SysEndTime) SELECT n.LoanID, a.AssetID, b.Borrowed_To, b.Quantity, CONVERT(date, b.Date, 23), b.ID, b.[Mobile No], b.Telephone, b.[Physical Address], b.[Seriel Numbers], b.[Borrow ID], b.SysStartTime, b.SysEndTime FROM dbo.FurniBorrowed b JOIN dbo.Assets a ON a.CategoryID = 1 AND a.Code = b.Barcode JOIN #loans n ON n.CategoryID = 1 AND n.OldNumber = b.[Borrow ID];
SET IDENTITY_INSERT dbo.AssetLoans OFF;
INSERT INTO dbo.AssetLoanHistory (LoanID, AssetID, BorrowedTo, Quantity, LoanDate, IdNumber, Mobile, Telephone, Address, SerialNumbers, OldNumber, SysStartTime, SysEndTime) SELECT n.LoanID, a.AssetID, b.Borrowed_To, b.Quantity, CONVERT(date, b.Date, 23), b.ID, b.[Mobile No], b.Telephone, b.[Physical Address], b.[Seriel Numbers], b.[Borrow ID], b.SysStartTime, b.SysEndTime FROM dbo.FurnitureHistory b JOIN dbo.Assets a ON a.CategoryID = 1 AND a.Code = b.Barcode JOIN #loans n ON n.CategoryID = 1 AND n.OldNumber = b.[Borrow ID];
INSERT INTO dbo.AssetReturns (AssetID, ReturnedBy, Quantity, ReturnDate, MissingSerials)
SELECT a.AssetID, b.Name, b.Quantity, CONVERT(date, b.[Returned Date], 23), b.[Missing SrlNumber] FROM dbo.FurniReturned b JOIN dbo.Assets a ON a.CategoryID = 1 AND a.Code = b.Barcode;
INSERT INTO dbo.AssetDamage (AssetID, Quantity, DamageDate, DamagedSerials)
SELECT a.AssetID, b.Quantity, CONVERT(date, b.[Registered Date], 23), b.[Damaged SrlNo] FROM dbo.FurniDamaged b JOIN dbo.Assets a ON a.CategoryID = 1 AND a.Code = b.Barcode;
GO
INSERT INTO dbo.AssetCategories (CategoryID, Name, NextCode, MobileRequired, MissingSerialsRequired)
SELECT 2, N'Instruments', ISNULL(CONVERT(int, last_value), 0) + 1, 0, 0 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.InstruCodes');
INSERT INTO dbo.Assets (CategoryID, Code, Name, Quantity, RegisteredDate)
SELECT 2, c.Barcode, c.Name, s.Quantity, CONVERT(date, s.[Registered Date], 23) FROM dbo.InstruCodes c LEFT JOIN dbo.AddNewInstru s ON s.Barcode = c.Barcode ORDER BY c.Barcode;
INSERT INTO #loans (CategoryID, OldNumber)
SELECT 2, x.Number FROM (SELECT [Borrow ID] FROM dbo.InstruBorrowed UNION SELECT [Borrow ID] FROM dbo.InstruHistory) x (Number) ORDER BY x.Number;
SET IDENTITY_INSERT dbo.AssetLoans ON;
INSERT INTO dbo.AssetLoans (LoanID, AssetID, BorrowedTo, Quantity, LoanDate, IdNumber, Mobile, Telephone, Address, SerialNumbers, OldNumber, SysStartTime, SysEndTime) SELECT n.LoanID, a.AssetID, b.Borrowed_To, b.Quantity, CONVERT(date, b.Date, 23), b.ID, b.[Mobile No], b.Telephone, b.[Physical Address], b.[Seriel Numbers], b.[Borrow ID], b.SysStartTime, b.SysEndTime FROM dbo.InstruBorrowed b JOIN dbo.Assets a ON a.CategoryID = 2 AND a.Code = b.Barcode JOIN #loans n ON n.CategoryID = 2 AND n.OldNumber = b.[Borrow ID];
SET IDENTITY_INSERT dbo.AssetLoans OFF;
INSERT INTO dbo.AssetLoanHistory (LoanID, AssetID, BorrowedTo, Quantity, LoanDate, IdNumber, Mobile, Telephone, Address, SerialNumbers, OldNumber, SysStartTime, SysEndTime) SELECT n.LoanID, a.AssetID, b.Borrowed_To, b.Quantity, CONVERT(date, b.Date, 23), b.ID, b.[Mobile No], b.Telephone, b.[Physical Address], b.[Seriel Numbers], b.[Borrow ID], b.SysStartTime, b.SysEndTime FROM dbo.InstruHistory b JOIN dbo.Assets a ON a.CategoryID = 2 AND a.Code = b.Barcode JOIN #loans n ON n.CategoryID = 2 AND n.OldNumber = b.[Borrow ID];
INSERT INTO dbo.AssetReturns (AssetID, ReturnedBy, Quantity, ReturnDate, MissingSerials)
SELECT a.AssetID, b.Name, b.Quantity, CONVERT(date, b.[Returned Date], 23), b.[Missing SrlNumber] FROM dbo.InstruReturned b JOIN dbo.Assets a ON a.CategoryID = 2 AND a.Code = b.Barcode;
INSERT INTO dbo.AssetDamage (AssetID, Quantity, DamageDate, DamagedSerials)
SELECT a.AssetID, b.Quantity, CONVERT(date, b.[Registered Date], 23), b.[Damaged SrlNo] FROM dbo.InstruDamaged b JOIN dbo.Assets a ON a.CategoryID = 2 AND a.Code = b.Barcode;
GO
INSERT INTO dbo.AssetCategories (CategoryID, Name, NextCode, MobileRequired, MissingSerialsRequired)
SELECT 3, N'Kitchen', ISNULL(CONVERT(int, last_value), 0) + 1, 0, 0 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.KitchenCodes');
INSERT INTO dbo.Assets (CategoryID, Code, Name, Quantity, RegisteredDate)
SELECT 3, c.Barcode, c.Name, s.Quantity, CONVERT(date, s.[Registered Date], 23) FROM dbo.KitchenCodes c LEFT JOIN dbo.AddNewKitchen s ON s.Barcode = c.Barcode ORDER BY c.Barcode;
INSERT INTO #loans (CategoryID, OldNumber)
SELECT 3, x.Number FROM (SELECT [Borrow ID] FROM dbo.KitchenBorrowed UNION SELECT [Borrow ID] FROM dbo.KitchenHistory) x (Number) ORDER BY x.Number;
SET IDENTITY_INSERT dbo.AssetLoans ON;
INSERT INTO dbo.AssetLoans (LoanID, AssetID, BorrowedTo, Quantity, LoanDate, IdNumber, Mobile, Telephone, Address, SerialNumbers, OldNumber, SysStartTime, SysEndTime) SELECT n.LoanID, a.AssetID, b.Borrowed_To, b.Quantity, CONVERT(date, b.Date, 23), b.ID, b.[Mobile No], b.Telephone, b.[Physical Address], b.[Seriel Numbers], b.[Borrow ID], b.SysStartTime, b.SysEndTime FROM dbo.KitchenBorrowed b JOIN dbo.Assets a ON a.CategoryID = 3 AND a.Code = b.Barcode JOIN #loans n ON n.CategoryID = 3 AND n.OldNumber = b.[Borrow ID];
SET IDENTITY_INSERT dbo.AssetLoans OFF;
INSERT INTO dbo.AssetLoanHistory (LoanID, AssetID, BorrowedTo, Quantity, LoanDate, IdNumber, Mobile, Telephone, Address, SerialNumbers, OldNumber, SysStartTime, SysEndTime) SELECT n.LoanID, a.AssetID, b.Borrowed_To, b.Quantity, CONVERT(date, b.Date, 23), b.ID, b.[Mobile No], b.Telephone, b.[Physical Address], b.[Seriel Numbers], b.[Borrow ID], b.SysStartTime, b.SysEndTime FROM dbo.KitchenHistory b JOIN dbo.Assets a ON a.CategoryID = 3 AND a.Code = b.Barcode JOIN #loans n ON n.CategoryID = 3 AND n.OldNumber = b.[Borrow ID];
INSERT INTO dbo.AssetReturns (AssetID, ReturnedBy, Quantity, ReturnDate, MissingSerials)
SELECT a.AssetID, b.Name, b.Quantity, CONVERT(date, b.[Returned Date], 23), b.[Missing SrlNumber] FROM dbo.KitchenReturned b JOIN dbo.Assets a ON a.CategoryID = 3 AND a.Code = b.Barcode;
INSERT INTO dbo.AssetDamage (AssetID, Quantity, DamageDate, DamagedSerials)
SELECT a.AssetID, b.Quantity, CONVERT(date, b.[Registered Date], 23), b.[Damaged SrlNo] FROM dbo.KitchenDamaged b JOIN dbo.Assets a ON a.CategoryID = 3 AND a.Code = b.Barcode;
GO
INSERT INTO dbo.AssetCategories (CategoryID, Name, NextCode, MobileRequired, MissingSerialsRequired)
SELECT 4, N'Tools', ISNULL(CONVERT(int, last_value), 0) + 1, 0, 0 FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.ToolCodes');
INSERT INTO dbo.Assets (CategoryID, Code, Name, Quantity, RegisteredDate)
SELECT 4, c.Barcode, c.Name, s.Quantity, CONVERT(date, s.[Registered Date], 23) FROM dbo.ToolCodes c LEFT JOIN dbo.AddNewTool s ON s.Barcode = c.Barcode ORDER BY c.Barcode;
INSERT INTO #loans (CategoryID, OldNumber)
SELECT 4, x.Number FROM (SELECT [Borrow ID] FROM dbo.ToolBorrowed UNION SELECT [Borrow ID] FROM dbo.ToolHistory) x (Number) ORDER BY x.Number;
SET IDENTITY_INSERT dbo.AssetLoans ON;
INSERT INTO dbo.AssetLoans (LoanID, AssetID, BorrowedTo, Quantity, LoanDate, IdNumber, Mobile, Telephone, Address, SerialNumbers, OldNumber, SysStartTime, SysEndTime) SELECT n.LoanID, a.AssetID, b.Borrowed_To, b.Quantity, CONVERT(date, b.Date, 23), b.ID, b.[Mobile No], b.Telephone, b.[Physical Address], b.[Seriel Numbers], b.[Borrow ID], b.SysStartTime, b.SysEndTime FROM dbo.ToolBorrowed b JOIN dbo.Assets a ON a.CategoryID = 4 AND a.Code = b.Barcode JOIN #loans n ON n.CategoryID = 4 AND n.OldNumber = b.[Borrow ID];
SET IDENTITY_INSERT dbo.AssetLoans OFF;
INSERT INTO dbo.AssetLoanHistory (LoanID, AssetID, BorrowedTo, Quantity, LoanDate, IdNumber, Mobile, Telephone, Address, SerialNumbers, OldNumber, SysStartTime, SysEndTime) SELECT n.LoanID, a.AssetID, b.Borrowed_To, b.Quantity, CONVERT(date, b.Date, 23), b.ID, b.[Mobile No], b.Telephone, b.[Physical Address], b.[Seriel Numbers], b.[Borrow ID], b.SysStartTime, b.SysEndTime FROM dbo.ToolHistory b JOIN dbo.Assets a ON a.CategoryID = 4 AND a.Code = b.Barcode JOIN #loans n ON n.CategoryID = 4 AND n.OldNumber = b.[Borrow ID];
INSERT INTO dbo.AssetReturns (AssetID, ReturnedBy, Quantity, ReturnDate, MissingSerials)
SELECT a.AssetID, b.Name, b.Quantity, CONVERT(date, b.[Returned Date], 23), b.[Missing SrlNumber] FROM dbo.ToolReturned b JOIN dbo.Assets a ON a.CategoryID = 4 AND a.Code = b.Barcode;
INSERT INTO dbo.AssetDamage (AssetID, Quantity, DamageDate, DamagedSerials)
SELECT a.AssetID, b.Quantity, CONVERT(date, b.[Registered Date], 23), b.[Damaged SrlNo] FROM dbo.ToolDamaged b JOIN dbo.Assets a ON a.CategoryID = 4 AND a.Code = b.Barcode;
GO
-- A deleted loan can have the highest number, and a number in the history must never be used again.
DECLARE @last int = (SELECT ISNULL(MAX(LoanID), 0) FROM #loans);
IF @last > 0 DBCC CHECKIDENT ('dbo.AssetLoans', RESEED, @last) WITH NO_INFOMSGS;
DROP TABLE #loans;
ALTER TABLE dbo.AssetLoans ADD PERIOD FOR SYSTEM_TIME (SysStartTime, SysEndTime);
GO
ALTER TABLE dbo.AssetLoans SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.AssetLoanHistory, DATA_CONSISTENCY_CHECK = ON))
GO
ALTER TABLE dbo.FurniBorrowed SET (SYSTEM_VERSIONING = OFF)
GO
DROP TABLE dbo.FurniCodes; DELETE FROM dbo.TableAreas WHERE TableName = 'FurniCodes'
GO
DROP TABLE dbo.AddNewFurni; DELETE FROM dbo.TableAreas WHERE TableName = 'AddNewFurni'
GO
DROP TABLE dbo.FurniBorrowed; DELETE FROM dbo.TableAreas WHERE TableName = 'FurniBorrowed'
GO
DROP TABLE dbo.FurnitureHistory; DELETE FROM dbo.TableAreas WHERE TableName = 'FurnitureHistory'
GO
DROP TABLE dbo.FurniReturned; DELETE FROM dbo.TableAreas WHERE TableName = 'FurniReturned'
GO
DROP TABLE dbo.FurniDamaged; DELETE FROM dbo.TableAreas WHERE TableName = 'FurniDamaged'
GO
ALTER TABLE dbo.InstruBorrowed SET (SYSTEM_VERSIONING = OFF)
GO
DROP TABLE dbo.InstruCodes; DELETE FROM dbo.TableAreas WHERE TableName = 'InstruCodes'
GO
DROP TABLE dbo.AddNewInstru; DELETE FROM dbo.TableAreas WHERE TableName = 'AddNewInstru'
GO
DROP TABLE dbo.InstruBorrowed; DELETE FROM dbo.TableAreas WHERE TableName = 'InstruBorrowed'
GO
DROP TABLE dbo.InstruHistory; DELETE FROM dbo.TableAreas WHERE TableName = 'InstruHistory'
GO
DROP TABLE dbo.InstruReturned; DELETE FROM dbo.TableAreas WHERE TableName = 'InstruReturned'
GO
DROP TABLE dbo.InstruDamaged; DELETE FROM dbo.TableAreas WHERE TableName = 'InstruDamaged'
GO
ALTER TABLE dbo.KitchenBorrowed SET (SYSTEM_VERSIONING = OFF)
GO
DROP TABLE dbo.KitchenCodes; DELETE FROM dbo.TableAreas WHERE TableName = 'KitchenCodes'
GO
DROP TABLE dbo.AddNewKitchen; DELETE FROM dbo.TableAreas WHERE TableName = 'AddNewKitchen'
GO
DROP TABLE dbo.KitchenBorrowed; DELETE FROM dbo.TableAreas WHERE TableName = 'KitchenBorrowed'
GO
DROP TABLE dbo.KitchenHistory; DELETE FROM dbo.TableAreas WHERE TableName = 'KitchenHistory'
GO
DROP TABLE dbo.KitchenReturned; DELETE FROM dbo.TableAreas WHERE TableName = 'KitchenReturned'
GO
DROP TABLE dbo.KitchenDamaged; DELETE FROM dbo.TableAreas WHERE TableName = 'KitchenDamaged'
GO
ALTER TABLE dbo.ToolBorrowed SET (SYSTEM_VERSIONING = OFF)
GO
DROP TABLE dbo.ToolCodes; DELETE FROM dbo.TableAreas WHERE TableName = 'ToolCodes'
GO
DROP TABLE dbo.AddNewTool; DELETE FROM dbo.TableAreas WHERE TableName = 'AddNewTool'
GO
DROP TABLE dbo.ToolBorrowed; DELETE FROM dbo.TableAreas WHERE TableName = 'ToolBorrowed'
GO
DROP TABLE dbo.ToolHistory; DELETE FROM dbo.TableAreas WHERE TableName = 'ToolHistory'
GO
DROP TABLE dbo.ToolReturned; DELETE FROM dbo.TableAreas WHERE TableName = 'ToolReturned'
GO
DROP TABLE dbo.ToolDamaged; DELETE FROM dbo.TableAreas WHERE TableName = 'ToolDamaged'
GO
INSERT INTO dbo.TableAreas (TableName, Area) VALUES ('AssetCategories', 'Assets'), ('Assets', 'Assets'), ('AssetLoans', 'Assets'), ('AssetReturns', 'Assets'), ('AssetDamage', 'Assets')
GO
EXEC dbo.RefreshAuditTriggers
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (9, '009_shared_assets')
GO
CREATE TABLE dbo.FinanceAccounts (
    AccountID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceAccounts PRIMARY KEY,
    Name nvarchar(60) NOT NULL CONSTRAINT UX_FinanceAccounts_Name UNIQUE,
    Type varchar(20) NOT NULL CONSTRAINT CK_FinanceAccounts_Type CHECK (Type IN ('Cash', 'Bank', 'Mobile money')),
    OpeningBalance decimal(18, 2) NOT NULL CONSTRAINT DF_FinanceAccounts_Opening DEFAULT 0,
    OpeningDate date NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_FinanceAccounts_Active DEFAULT 1);
CREATE TABLE dbo.PaymentMethods (
    MethodID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PaymentMethods PRIMARY KEY,
    Name nvarchar(40) NOT NULL CONSTRAINT UX_PaymentMethods_Name UNIQUE,
    IsActive bit NOT NULL CONSTRAINT DF_PaymentMethods_Active DEFAULT 1);
CREATE TABLE dbo.FinanceCategories (
    CategoryID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceCategories PRIMARY KEY,
    Kind varchar(10) NOT NULL CONSTRAINT CK_FinanceCategories_Kind CHECK (Kind IN ('Income', 'Expense')),
    Type varchar(10) NOT NULL,
    Name nvarchar(50) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_FinanceCategories_Active DEFAULT 1,
    CONSTRAINT UX_FinanceCategories_Name UNIQUE (Kind, Name),
    CONSTRAINT CK_FinanceCategories_Type CHECK (Type = 'Other' OR (Kind = 'Income' AND Type IN ('Tithe', 'Offering', 'Donation'))));
CREATE TABLE dbo.FinanceYears (
    YearID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceYears PRIMARY KEY,
    Name nvarchar(20) NOT NULL CONSTRAINT UX_FinanceYears_Name UNIQUE,
    StartDate date NOT NULL CONSTRAINT UX_FinanceYears_Start UNIQUE,
    EndDate date NOT NULL,
    CONSTRAINT CK_FinanceYears_Dates CHECK (DAY(StartDate) = 1 AND EndDate = DATEADD(day, -1, DATEADD(year, 1, StartDate))));
CREATE TABLE dbo.FinancePeriods ( -- The twelve months of a financial year.
    PeriodID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinancePeriods PRIMARY KEY,
    YearID int NOT NULL CONSTRAINT FK_FinancePeriods_Years REFERENCES dbo.FinanceYears (YearID),
    StartDate date NOT NULL CONSTRAINT UX_FinancePeriods_Start UNIQUE,
    EndDate AS EOMONTH(StartDate) PERSISTED,
    IsClosed bit NOT NULL CONSTRAINT DF_FinancePeriods_Closed DEFAULT 0,
    ClosedBy nvarchar(200) NULL,
    ClosedAt datetime2(0) NULL,
    CONSTRAINT CK_FinancePeriods_Start CHECK (DAY(StartDate) = 1));
CREATE TABLE dbo.FinanceTransactions (
    TransactionID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceTransactions PRIMARY KEY,
    Kind varchar(10) NOT NULL CONSTRAINT CK_FinanceTransactions_Kind CHECK (Kind IN ('Income', 'Expense', 'Transfer')),
    Seq int NOT NULL, -- Counts without gaps for each kind.
    Number AS CONVERT(varchar(12), CASE Kind WHEN 'Income' THEN 'R' WHEN 'Expense' THEN 'V' ELSE 'T' END + RIGHT('00000' + CONVERT(varchar(10), Seq), CASE WHEN Seq > 99999 THEN 10 ELSE 5 END)) PERSISTED,
    Date date NOT NULL,
    Description nvarchar(100) NOT NULL,
    Amount decimal(18, 2) NOT NULL CONSTRAINT CK_FinanceTransactions_Amount CHECK (Amount > 0),
    CategoryID int NULL CONSTRAINT FK_FinanceTransactions_Categories REFERENCES dbo.FinanceCategories (CategoryID),
    AccountID int NOT NULL CONSTRAINT FK_FinanceTransactions_Accounts REFERENCES dbo.FinanceAccounts (AccountID),
    ToAccountID int NULL CONSTRAINT FK_FinanceTransactions_ToAccounts REFERENCES dbo.FinanceAccounts (AccountID),
    MethodID int NOT NULL CONSTRAINT FK_FinanceTransactions_Methods REFERENCES dbo.PaymentMethods (MethodID),
    MemberID int NULL, -- The giver, when a member. No foreign key: removing a member must not touch the books.
    Party nvarchar(100) NULL, -- Received from, or paid to. Kept as text for the same reason.
    Reference nvarchar(50) NULL,
    Notes nvarchar(500) NULL,
    Status varchar(10) NOT NULL CONSTRAINT CK_FinanceTransactions_Status CHECK (Status IN ('Pending', 'Posted', 'Rejected', 'Void')),
    CreatedBy nvarchar(200) NOT NULL CONSTRAINT DF_FinanceTransactions_By DEFAULT dbo.AuditUser(),
    CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_FinanceTransactions_At DEFAULT SYSDATETIME(),
    DecidedBy nvarchar(200) NULL, -- Approved or rejected by.
    DecidedAt datetime2(0) NULL,
    VoidedBy nvarchar(200) NULL,
    VoidedAt datetime2(0) NULL,
    Reason nvarchar(200) NULL, -- Why it was rejected or voided.
    RecurringID int NULL,
    ReplacesID int NULL CONSTRAINT FK_FinanceTransactions_Replaces REFERENCES dbo.FinanceTransactions (TransactionID),
    OldRecordID int NULL, -- The number in IncomeTbl or ExpenseTbl.
    CONSTRAINT UX_FinanceTransactions_Seq UNIQUE (Kind, Seq),
    CONSTRAINT CK_FinanceTransactions_Shape CHECK (
        (Kind = 'Transfer' AND CategoryID IS NULL AND ToAccountID IS NOT NULL AND ToAccountID <> AccountID)
        OR (Kind <> 'Transfer' AND CategoryID IS NOT NULL AND ToAccountID IS NULL)),
    CONSTRAINT CK_FinanceTransactions_Reason CHECK (Status NOT IN ('Rejected', 'Void') OR LEN(Reason) > 0));
CREATE INDEX IX_FinanceTransactions_Date ON dbo.FinanceTransactions (Date, Status) INCLUDE (Kind, Amount, CategoryID, AccountID, ToAccountID);
CREATE INDEX IX_FinanceTransactions_Category ON dbo.FinanceTransactions (CategoryID, Date) INCLUDE (Amount, Status);
CREATE INDEX IX_FinanceTransactions_Account ON dbo.FinanceTransactions (AccountID, Date) INCLUDE (Amount, Status, Kind);
CREATE INDEX IX_FinanceTransactions_ToAccount ON dbo.FinanceTransactions (ToAccountID, Date) INCLUDE (Amount, Status) WHERE ToAccountID IS NOT NULL;
CREATE TABLE dbo.FinanceBudgets (
    YearID int NOT NULL CONSTRAINT FK_FinanceBudgets_Years REFERENCES dbo.FinanceYears (YearID),
    CategoryID int NOT NULL CONSTRAINT FK_FinanceBudgets_Categories REFERENCES dbo.FinanceCategories (CategoryID),
    Amount decimal(18, 2) NOT NULL CONSTRAINT CK_FinanceBudgets_Amount CHECK (Amount >= 0),
    CONSTRAINT PK_FinanceBudgets PRIMARY KEY (YearID, CategoryID));
CREATE TABLE dbo.FinanceRecurring (
    RecurringID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceRecurring PRIMARY KEY,
    Kind varchar(10) NOT NULL CONSTRAINT CK_FinanceRecurring_Kind CHECK (Kind IN ('Income', 'Expense')),
    Description nvarchar(100) NOT NULL,
    Amount decimal(18, 2) NOT NULL CONSTRAINT CK_FinanceRecurring_Amount CHECK (Amount > 0),
    CategoryID int NOT NULL CONSTRAINT FK_FinanceRecurring_Categories REFERENCES dbo.FinanceCategories (CategoryID),
    AccountID int NOT NULL CONSTRAINT FK_FinanceRecurring_Accounts REFERENCES dbo.FinanceAccounts (AccountID),
    MethodID int NOT NULL CONSTRAINT FK_FinanceRecurring_Methods REFERENCES dbo.PaymentMethods (MethodID),
    Party nvarchar(100) NULL,
    Frequency varchar(10) NOT NULL CONSTRAINT CK_FinanceRecurring_Frequency CHECK (Frequency IN ('Weekly', 'Monthly', 'Quarterly', 'Yearly')),
    StartDate date NOT NULL,
    EndDate date NULL,
    TimesRecorded int NOT NULL CONSTRAINT DF_FinanceRecurring_Times DEFAULT 0,
    NextDate date NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_FinanceRecurring_Active DEFAULT 1);
ALTER TABLE dbo.FinanceTransactions ADD CONSTRAINT FK_FinanceTransactions_Recurring FOREIGN KEY (RecurringID) REFERENCES dbo.FinanceRecurring (RecurringID);
CREATE UNIQUE INDEX UX_FinanceTransactions_Recurring ON dbo.FinanceTransactions (RecurringID, Date) WHERE RecurringID IS NOT NULL AND ReplacesID IS NULL;
CREATE TABLE dbo.FinanceReconciliations (
    ReconciliationID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FinanceReconciliations PRIMARY KEY,
    AccountID int NOT NULL CONSTRAINT FK_FinanceReconciliations_Accounts REFERENCES dbo.FinanceAccounts (AccountID),
    StatementDate date NOT NULL,
    StatementBalance decimal(18, 2) NOT NULL,
    CompletedBy nvarchar(200) NOT NULL CONSTRAINT DF_FinanceReconciliations_By DEFAULT dbo.AuditUser(),
    CompletedAt datetime2(0) NOT NULL CONSTRAINT DF_FinanceReconciliations_At DEFAULT SYSDATETIME(),
    CONSTRAINT UX_FinanceReconciliations_Date UNIQUE (AccountID, StatementDate));
CREATE TABLE dbo.FinanceReconciledItems ( -- A transfer is on the statements of two accounts.
    TransactionID int NOT NULL CONSTRAINT FK_FinanceReconciledItems_Transactions REFERENCES dbo.FinanceTransactions (TransactionID),
    AccountID int NOT NULL CONSTRAINT FK_FinanceReconciledItems_Accounts REFERENCES dbo.FinanceAccounts (AccountID),
    ReconciliationID int NOT NULL CONSTRAINT FK_FinanceReconciledItems_Reconciliations REFERENCES dbo.FinanceReconciliations (ReconciliationID),
    CONSTRAINT PK_FinanceReconciledItems PRIMARY KEY (TransactionID, AccountID));
CREATE INDEX IX_FinanceReconciledItems_Reconciliation ON dbo.FinanceReconciledItems (ReconciliationID);
CREATE TABLE dbo.FinanceSettings (
    SettingsID int NOT NULL CONSTRAINT PK_FinanceSettings PRIMARY KEY CONSTRAINT CK_FinanceSettings_One CHECK (SettingsID = 1),
    ApprovalLimit decimal(18, 2) NULL CONSTRAINT CK_FinanceSettings_Limit CHECK (ApprovalLimit > 0), -- Expenses from this amount need a second person. Empty: never.
    ChurchName nvarchar(100) NOT NULL,
    ChurchDetails nvarchar(250) NULL);
INSERT INTO dbo.FinanceSettings (SettingsID, ChurchName) VALUES (1, N'Church');
INSERT INTO dbo.PaymentMethods (Name) VALUES (N'Cash'), (N'Bank transfer'), (N'Mobile money'), (N'Cheque'), (N'Card'), (N'Not recorded');
GO
CREATE VIEW dbo.FinanceLedger AS -- What each posted transaction does to an account.
SELECT TransactionID, AccountID, Date, Kind, CASE Kind WHEN 'Income' THEN Amount ELSE -Amount END AS Change FROM dbo.FinanceTransactions WHERE Status = 'Posted'
UNION ALL
SELECT TransactionID, ToAccountID, Date, Kind, Amount FROM dbo.FinanceTransactions WHERE Status = 'Posted' AND Kind = 'Transfer';
GO
CREATE PROCEDURE dbo.AddFinanceYear @Start date AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.FinanceYears WHERE StartDate <= DATEADD(day, -1, DATEADD(year, 1, @Start)) AND EndDate >= @Start)
        THROW 50111, 'A financial year already covers some of these months.', 1;
    INSERT INTO dbo.FinanceYears (Name, StartDate, EndDate)
    VALUES (CONVERT(varchar(4), YEAR(@Start)) + CASE WHEN MONTH(@Start) = 1 THEN '' ELSE '/' + CONVERT(varchar(4), YEAR(@Start) + 1) END, @Start, DATEADD(day, -1, DATEADD(year, 1, @Start)));
    DECLARE @year int = SCOPE_IDENTITY();
    INSERT INTO dbo.FinancePeriods (YearID, StartDate)
    SELECT @year, DATEADD(month, n, @Start) FROM (VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9), (10), (11)) m (n);
END;
GO
-- One year for every calendar year with records, and the current one.
DECLARE @year int;
DECLARE years CURSOR LOCAL STATIC FOR
    SELECT YEAR(Date) FROM dbo.IncomeTbl UNION SELECT YEAR(Date) FROM dbo.ExpenseTbl UNION SELECT YEAR(GETDATE()) ORDER BY 1;
OPEN years;
FETCH NEXT FROM years INTO @year;
WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @start date = DATEFROMPARTS(@year, 1, 1);
    EXEC dbo.AddFinanceYear @start;
    FETCH NEXT FROM years INTO @year;
END;
-- A category of both kinds of records becomes two. A category without records could be meant for either, so it becomes two as well.
INSERT INTO dbo.FinanceCategories (Kind, Type, Name, IsActive)
SELECT k.Kind, CASE WHEN k.Kind = 'Expense' THEN 'Other' WHEN n.Name LIKE '%tithe%' THEN 'Tithe' WHEN n.Name LIKE '%offering%' THEN 'Offering' WHEN n.Name LIKE '%donation%' THEN 'Donation' ELSE 'Other' END,
    n.Name, CASE WHEN EXISTS (SELECT 1 FROM dbo.Category c WHERE c.Name = n.Name) THEN 1 ELSE 0 END
FROM (SELECT Name FROM dbo.Category UNION SELECT Category FROM dbo.IncomeTbl UNION SELECT Category FROM dbo.ExpenseTbl) n
CROSS JOIN (VALUES ('Income'), ('Expense')) k (Kind)
CROSS APPLY (SELECT (SELECT COUNT(*) FROM dbo.IncomeTbl WHERE Category = n.Name) AS Income, (SELECT COUNT(*) FROM dbo.ExpenseTbl WHERE Category = n.Name) AS Expense) u
WHERE u.Income + u.Expense = 0 OR (k.Kind = 'Income' AND u.Income > 0) OR (k.Kind = 'Expense' AND u.Expense > 0)
ORDER BY k.Kind DESC, n.Name;
-- The old records do not say where the money was kept.
INSERT INTO dbo.FinanceAccounts (Name, Type, OpeningDate)
SELECT N'Main account', 'Cash', ISNULL(MIN(Date), DATEFROMPARTS(YEAR(GETDATE()), 1, 1)) FROM (SELECT Date FROM dbo.IncomeTbl UNION ALL SELECT Date FROM dbo.ExpenseTbl) d;
INSERT INTO dbo.FinanceTransactions (Kind, Seq, Date, Description, Amount, CategoryID, AccountID, MethodID, Status, CreatedBy, OldRecordID)
SELECT o.Kind, ROW_NUMBER() OVER (PARTITION BY o.Kind ORDER BY o.Date, o.ID), o.Date, o.Name, o.Amount, c.CategoryID, a.AccountID, m.MethodID, 'Posted', N'(earlier version)', o.ID
FROM (SELECT 'Income' AS Kind, IncomeID AS ID, Name, Amount, Category, Date FROM dbo.IncomeTbl
      UNION ALL SELECT 'Expense', ExpenseID, Name, Amount, Category, Date FROM dbo.ExpenseTbl) o
JOIN dbo.FinanceCategories c ON c.Kind = o.Kind AND c.Name = o.Category
CROSS JOIN dbo.FinanceAccounts a
JOIN dbo.PaymentMethods m ON m.Name = N'Not recorded';
GO
DROP TABLE dbo.IncomeTbl, dbo.ExpenseTbl, dbo.Category
GO
CREATE PROCEDURE dbo.CheckFinanceManager AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.IsChurchProgram() = 1 AND dbo.UserLevel('Finance') < 3
        THROW 50100, 'Only someone who manages the finances may do this. Nothing was saved.', 1;
END;
GO
CREATE TRIGGER dbo.TR_FinancePeriods_Rules ON dbo.FinancePeriods AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted) RETURN;
    EXEC dbo.CheckFinanceManager;
    IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.PeriodID = i.PeriodID JOIN dbo.FinanceTransactions t ON t.Date BETWEEN i.StartDate AND i.EndDate
               WHERE i.IsClosed = 1 AND d.IsClosed = 0 AND t.Status = 'Pending')
        THROW 50112, 'Records in this month still wait for approval. Approve or reject them first.', 1;
END;
GO
CREATE TRIGGER dbo.TR_FinanceSettings_Rules ON dbo.FinanceSettings AFTER INSERT, UPDATE, DELETE AS
    EXEC dbo.CheckFinanceManager;
GO
-- The rules of the books. They hold for every program that writes to the table.
CREATE TRIGGER dbo.TR_FinanceTransactions_Rules ON dbo.FinanceTransactions AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @program bit = dbo.IsChurchProgram();
    IF NOT EXISTS (SELECT 1 FROM inserted)
    BEGIN
        IF @program = 1 AND EXISTS (SELECT 1 FROM deleted) THROW 50113, 'Financial records are never deleted. Void the record instead, with a reason.', 1;
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM (SELECT Date FROM inserted UNION SELECT Date FROM deleted) x WHERE NOT EXISTS (SELECT 1 FROM dbo.FinancePeriods p WHERE x.Date BETWEEN p.StartDate AND p.EndDate))
        THROW 50114, 'There is no financial year for this date. Add the year under Setup first.', 1;
    IF EXISTS (SELECT 1 FROM (SELECT Date FROM inserted UNION SELECT Date FROM deleted) x JOIN dbo.FinancePeriods p ON x.Date BETWEEN p.StartDate AND p.EndDate WHERE p.IsClosed = 1)
        THROW 50115, 'This month is closed, so its records cannot change. Reopen it under Setup, or use a later date.', 1;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.FinanceAccounts a ON a.AccountID IN (i.AccountID, i.ToAccountID) WHERE i.Date < a.OpeningDate)
        THROW 50116, 'The date is before the opening date of the account.', 1;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.FinanceCategories c ON c.CategoryID = i.CategoryID WHERE c.Kind <> i.Kind)
        THROW 50117, 'The category does not belong to this kind of record.', 1;
    IF EXISTS (SELECT 1 FROM deleted)
    BEGIN
        IF EXISTS (SELECT 1 FROM deleted d LEFT JOIN inserted i ON i.TransactionID = d.TransactionID
                   WHERE i.TransactionID IS NULL OR EXISTS (
                       SELECT d.Kind, d.Seq, d.Date, d.Description COLLATE Latin1_General_BIN2, d.Amount, d.CategoryID, d.AccountID, d.ToAccountID, d.MethodID, d.MemberID, d.Party COLLATE Latin1_General_BIN2, d.Reference COLLATE Latin1_General_BIN2, d.Notes COLLATE Latin1_General_BIN2, d.CreatedBy, d.CreatedAt
                       EXCEPT SELECT i.Kind, i.Seq, i.Date, i.Description COLLATE Latin1_General_BIN2, i.Amount, i.CategoryID, i.AccountID, i.ToAccountID, i.MethodID, i.MemberID, i.Party COLLATE Latin1_General_BIN2, i.Reference COLLATE Latin1_General_BIN2, i.Notes COLLATE Latin1_General_BIN2, i.CreatedBy, i.CreatedAt))
            THROW 50118, 'A saved record cannot be changed. Use Correct, which voids it and saves a new one.', 1;
        IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.TransactionID = i.TransactionID
                   WHERE NOT ((d.Status = 'Pending' AND i.Status IN ('Posted', 'Rejected', 'Void')) OR (d.Status = 'Posted' AND i.Status = 'Void')))
            THROW 50119, 'Someone has already dealt with this record. Refresh the list.', 1;
        IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.FinanceReconciledItems r ON r.TransactionID = i.TransactionID)
            THROW 50120, 'This record is part of a completed reconciliation. Undo the reconciliation first.', 1;
        IF @program = 1 AND EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.TransactionID = i.TransactionID
                                    WHERE NOT (d.Status = 'Pending' AND i.Status = 'Void' AND d.CreatedBy = dbo.AuditUser()))
            EXEC dbo.CheckFinanceManager;
        IF @program = 1 AND EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.TransactionID = i.TransactionID WHERE d.Status = 'Pending' AND i.Status = 'Posted' AND d.CreatedBy = dbo.AuditUser())
            THROW 50121, 'You entered this record, so someone else must approve it.', 1;
        IF @program = 1 AND EXISTS (SELECT 1 FROM inserted WHERE (Status IN ('Posted', 'Rejected') AND ISNULL(DecidedBy, '') <> dbo.AuditUser()) OR (Status = 'Void' AND ISNULL(VoidedBy, '') <> dbo.AuditUser()))
            THROW 50122, 'The name of the person who decided is missing.', 1;
        RETURN;
    END;
    IF @program = 1 AND EXISTS (SELECT 1 FROM inserted WHERE CreatedBy <> dbo.AuditUser() OR Status NOT IN ('Pending', 'Posted'))
        THROW 50122, 'The record does not name the person who entered it.', 1;
    IF @program = 1 AND EXISTS (SELECT 1 FROM inserted i JOIN dbo.FinanceSettings s ON i.Amount >= s.ApprovalLimit WHERE i.Kind = 'Expense' AND i.Status = 'Posted')
        THROW 50123, 'An expense of this size needs approval by a second person.', 1;
END;
GO
DELETE FROM dbo.TableAreas WHERE TableName IN ('IncomeTbl', 'ExpenseTbl', 'Category');
INSERT INTO dbo.TableAreas (TableName, Area) VALUES ('FinanceAccounts', 'Finance'), ('PaymentMethods', 'Finance'), ('FinanceCategories', 'Finance'), ('FinanceYears', 'Finance'),
    ('FinancePeriods', 'Finance'), ('FinanceTransactions', 'Finance'), ('FinanceBudgets', 'Finance'), ('FinanceRecurring', 'Finance'), ('FinanceReconciliations', 'Finance'),
    ('FinanceReconciledItems', 'Finance'), ('FinanceSettings', 'Finance');
EXEC dbo.RefreshAuditTriggers;
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (10, '010_finance_platform')
GO
-- National identity numbers have more digits than an int can hold, so a teacher with a complete number could not be saved.
ALTER TABLE dbo.PreSchoolTeacher ALTER COLUMN National_Id varchar(20) NULL;
GO
INSERT INTO dbo.SchemaVersions (Version, Name) VALUES (11, '011_national_ids')
GO
