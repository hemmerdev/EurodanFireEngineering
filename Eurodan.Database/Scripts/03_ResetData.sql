-- Prototype reset: clears ALL project, client, building and issue data.
-- Includes archived projects and records without a DEMO prefix.
-- BUILDINGCLASS rows and their IDs are preserved.
-- Tables, constraints, procedures, views and identity counters are preserved.

USE EurodanDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() != N'EurodanDB'
BEGIN
    THROW 50011, 'Select EurodanDB before running the reset script.', 1;
END;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Remove associations first to respect the foreign keys.
    DELETE FROM dbo.PROJECT_BUILDING;
    DELETE FROM dbo.PROJECT_BUILDINGCLASS;
    DELETE FROM dbo.PROJECT_TECHNICALISSUE;
    DELETE FROM dbo.PROJECT_ARCHIVELOG;

    -- Projects must be removed before their clients.
    DELETE FROM dbo.PROJECT;

    DELETE FROM dbo.CLIENT;
    DELETE FROM dbo.BUILDING;
    DELETE FROM dbo.TECHNICALISSUE;

    -- Deliberately leave dbo.BUILDINGCLASS unchanged.

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
GO

-- All counts should be 0 except BUILDINGCLASS, normally containing 16 rows.
SELECT N'CLIENT' AS TableName, COUNT(*) AS RemainingRows
FROM dbo.CLIENT

UNION ALL

SELECT N'BUILDING', COUNT(*)
FROM dbo.BUILDING

UNION ALL

SELECT N'TECHNICALISSUE', COUNT(*)
FROM dbo.TECHNICALISSUE

UNION ALL

SELECT N'PROJECT', COUNT(*)
FROM dbo.PROJECT

UNION ALL

SELECT N'PROJECT_BUILDING', COUNT(*)
FROM dbo.PROJECT_BUILDING

UNION ALL

SELECT N'PROJECT_BUILDINGCLASS', COUNT(*)
FROM dbo.PROJECT_BUILDINGCLASS

UNION ALL

SELECT N'PROJECT_TECHNICALISSUE', COUNT(*)
FROM dbo.PROJECT_TECHNICALISSUE

UNION ALL

SELECT N'BUILDINGCLASS (preserved)', COUNT(*)
FROM dbo.BUILDINGCLASS;
GO