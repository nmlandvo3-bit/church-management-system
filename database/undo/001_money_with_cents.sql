IF EXISTS (SELECT 1 FROM dbo.IncomeTbl WHERE Amount <> FLOOR(Amount) OR Amount > 2147483647)
   OR EXISTS (SELECT 1 FROM dbo.ExpenseTbl WHERE Amount <> FLOOR(Amount) OR Amount > 2147483647)
    THROW 50001, 'Undo stopped: some amounts now contain cents or are too large, and would be damaged.', 1;
ALTER TABLE dbo.IncomeTbl ALTER COLUMN Amount int NULL;
ALTER TABLE dbo.ExpenseTbl ALTER COLUMN Amount int NULL;
