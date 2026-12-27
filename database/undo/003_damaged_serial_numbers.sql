IF EXISTS (SELECT 1 FROM dbo.FurniDamaged WHERE [Damaged SrlNo] IS NOT NULL)
   OR EXISTS (SELECT 1 FROM dbo.InstruDamaged WHERE [Damaged SrlNo] IS NOT NULL)
   OR EXISTS (SELECT 1 FROM dbo.ToolDamaged WHERE [Damaged SrlNo] IS NOT NULL)
    THROW 50003, 'Undo stopped: serial numbers have been recorded and would be lost.', 1;
ALTER TABLE dbo.FurniDamaged DROP COLUMN [Damaged SrlNo];
ALTER TABLE dbo.InstruDamaged DROP COLUMN [Damaged SrlNo];
ALTER TABLE dbo.ToolDamaged DROP COLUMN [Damaged SrlNo];
