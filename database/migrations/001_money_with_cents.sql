-- Amounts become decimal so that cents are kept. Existing whole amounts keep their value.
ALTER TABLE dbo.IncomeTbl ALTER COLUMN Amount decimal(18, 2) NOT NULL;
ALTER TABLE dbo.ExpenseTbl ALTER COLUMN Amount decimal(18, 2) NOT NULL;
