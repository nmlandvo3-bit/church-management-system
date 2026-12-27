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
