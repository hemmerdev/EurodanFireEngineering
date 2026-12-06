USE EurodanDB;
GO

-- Check if the PROJECT table exists and if the CreationDate column does not exist
IF OBJECT_ID('dbo.PROJECT', 'U') IS NOT NULL
	AND COL_LENGTH('dbo.PROJECT', 'CreationDate') IS NULL
BEGIN
	ALTER TABLE dbo.PROJECT
	ADD CreationDate DATE NULL
		CONSTRAINT DF_PROJECT_CreationDate DEFAULT CONVERT(date, GETDATE());  -- GETDATE() returns the current date and time, but we convert it to date only
END;
