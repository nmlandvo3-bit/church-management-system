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
