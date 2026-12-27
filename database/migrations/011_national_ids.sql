-- National identity numbers have more digits than an int can hold, so a teacher with a complete number could not be saved.
ALTER TABLE dbo.PreSchoolTeacher ALTER COLUMN National_Id varchar(20) NULL;
