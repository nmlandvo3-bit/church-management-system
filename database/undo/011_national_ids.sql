IF EXISTS (SELECT 1 FROM dbo.PreSchoolTeacher WHERE National_Id IS NOT NULL AND ISNULL(CONVERT(varchar(20), TRY_CONVERT(int, National_Id)), '') <> National_Id)
    THROW 50004, 'Undo stopped: a national ID cannot be stored as a plain number.', 1;
ALTER TABLE dbo.PreSchoolTeacher ALTER COLUMN National_Id int NULL;
