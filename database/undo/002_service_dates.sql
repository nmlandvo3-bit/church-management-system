IF EXISTS (SELECT 1 FROM dbo.AECChurchServices WHERE LEN(Preacher) > 20)
    THROW 50002, 'Undo stopped: a preacher name is longer than 20 characters and would be cut.', 1;
ALTER TABLE dbo.AECChurchServices ALTER COLUMN Service_Date varchar(16) NULL;
GO
UPDATE dbo.AECChurchServices SET Service_Date = REPLACE(Service_Date, '-', '/');
ALTER TABLE dbo.AECChurchServices ALTER COLUMN Preacher varchar(20) NULL;
