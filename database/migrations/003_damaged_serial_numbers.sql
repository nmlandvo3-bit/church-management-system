-- The damaged-item screens already ask for a serial number. Only the kitchen table could store it.
ALTER TABLE dbo.FurniDamaged ADD [Damaged SrlNo] varchar(100) NULL;
ALTER TABLE dbo.InstruDamaged ADD [Damaged SrlNo] varchar(100) NULL;
ALTER TABLE dbo.ToolDamaged ADD [Damaged SrlNo] varchar(100) NULL;
