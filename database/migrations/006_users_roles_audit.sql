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
