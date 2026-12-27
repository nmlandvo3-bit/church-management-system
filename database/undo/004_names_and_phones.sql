IF EXISTS (SELECT 1 FROM dbo.NewMembers WHERE LEN(Fullname) > 25)
   OR EXISTS (SELECT 1 FROM dbo.Deaths WHERE LEN(Address) > 50)
   OR EXISTS (SELECT 1 FROM dbo.Converts WHERE LEN(Address) > 50)
   OR EXISTS (SELECT 1 FROM dbo.ChurchAbsence WHERE LEN(Address) > 50)
    THROW 50004, 'Undo stopped: a longer name or address has been recorded and would be cut.', 1;
IF EXISTS (SELECT 1 FROM dbo.ChurchAbsence WHERE ISNULL(CONVERT(varchar(20), TRY_CONVERT(int, Number)), '') <> Number)
   OR EXISTS (SELECT 1 FROM dbo.NewMembers WHERE Mobile IS NOT NULL AND ISNULL(CONVERT(varchar(20), TRY_CONVERT(int, Mobile)), '') <> Mobile)
   OR EXISTS (SELECT 1 FROM (SELECT Mobile FROM dbo.ChurchStuff UNION ALL SELECT Mobile FROM dbo.ChurchTeacher
                             UNION ALL SELECT Mobile FROM dbo.PreSchoolTeacher) p
              WHERE ISNULL(CONVERT(varchar(20), TRY_CONVERT(bigint, Mobile)), '') <> Mobile)
    THROW 50004, 'Undo stopped: a phone number cannot be stored as a plain number.', 1;
ALTER TABLE dbo.NewMembers ALTER COLUMN Fullname varchar(25) NULL;
ALTER TABLE dbo.Deaths ALTER COLUMN Address varchar(50) NOT NULL;
ALTER TABLE dbo.Converts ALTER COLUMN Address varchar(50) NOT NULL;
ALTER TABLE dbo.ChurchAbsence ALTER COLUMN Address varchar(50) NOT NULL;
ALTER TABLE dbo.ChurchAbsence ALTER COLUMN Number int NOT NULL;
ALTER TABLE dbo.NewMembers ALTER COLUMN Mobile int NULL;
ALTER TABLE dbo.ChurchStuff ALTER COLUMN Mobile bigint NOT NULL;
ALTER TABLE dbo.ChurchTeacher ALTER COLUMN Mobile bigint NOT NULL;
ALTER TABLE dbo.PreSchoolTeacher ALTER COLUMN Mobile bigint NOT NULL;
