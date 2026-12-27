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
