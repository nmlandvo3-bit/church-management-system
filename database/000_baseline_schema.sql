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
