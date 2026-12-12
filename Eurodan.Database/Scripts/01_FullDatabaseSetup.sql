-- Full database setup script for EurodanDB
-- The script is re-runnable and will create the database, tables, stored procedures, and views if they do not already exist. It will also seed all NCC 2025 building classes

-- Initial schema for EurodanDB
USE master;
GO

IF DB_ID(N'EurodanDB') IS NULL
BEGIN
	CREATE DATABASE EurodanDB;
END;
GO

USE EurodanDB;
GO

IF OBJECT_ID(N'dbo.CLIENT', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.CLIENT(
		ClientId INT PRIMARY KEY IDENTITY(1,1),
		CompanyName NVARCHAR(150) NOT NULL,
		ContactName NVARCHAR(100) NULL,
		Email NVARCHAR(254) NULL,
		Phone NVARCHAR(30) NULL
	);
END;

IF OBJECT_ID(N'dbo.PROJECT', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.PROJECT(
		ProjectId INT PRIMARY KEY IDENTITY(1,1),
		ProjectNumber NVARCHAR(30) NOT NULL,
			CONSTRAINT UQ_ProjectNumber UNIQUE (ProjectNumber),

		ProjectName NVARCHAR(200) NOT NULL,

		FeeProposalStatus VARCHAR(8) NOT NULL
			CONSTRAINT DF_PROJECT_FeeProposalStatus DEFAULT (N'Pending')
			CONSTRAINT CK_PROJECT_FeeProposalStatus
				CHECK (FeeProposalStatus IN (N'Pending', N'Approved')),

		ProjectManager NVARCHAR(100) NULL,
		BuildingSurveyor NVARCHAR(100) NULL,

		PbdbStatus VARCHAR(13) NULL
			CONSTRAINT CK_PROJECT_PbdbStatus
				CHECK (PbdbStatus IS NULL OR PbdbStatus IN (N'Completed', N'NotCompleted', N'NotApplicable')),

		FserStatus VARCHAR(13) NULL
			CONSTRAINT CK_PROJECT_FserStatus
				CHECK (FserStatus IS NULL OR FserStatus IN (N'Completed', N'NotCompleted', N'NotApplicable')),

		FeeProposalAmount Decimal(10,2) NULL,
		InvoicedAmount Decimal(10,2) NULL,
		OutstandingAmount Decimal(10,2) NULL,
		PaymentDueDate DATE NULL,

		IsArchived BIT NOT NULL
			CONSTRAINT DF_PROJECT_IsArchived DEFAULT 0,

		Comments NVARCHAR(MAX) NULL,

		CreationDate DATE NULL
			CONSTRAINT DF_PROJECT_CreationDate DEFAULT CONVERT(date, GETDATE()),  -- GETDATE() returns the current date and time, but we convert it to date only

		ClientId INT NOT NULL,
			CONSTRAINT FK_PROJECT_CLIENT 
				FOREIGN KEY (ClientId) REFERENCES dbo.CLIENT(ClientId)
	);
END;


IF OBJECT_ID(N'dbo.BUILDING', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.BUILDING(
		BuildingId INT PRIMARY KEY IDENTITY(1,1),
		Name NVARCHAR(150) NOT NULL,
		Address NVARCHAR(250) NOT NULL,
	);
END;

IF OBJECT_ID(N'dbo.PROJECT_BUILDING', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.PROJECT_BUILDING(
		ProjectId INT NOT NULL,
		BuildingId INT NOT NULL,

		CONSTRAINT PK_PROJECT_BUILDING 
			PRIMARY KEY (ProjectId, BuildingId),

		CONSTRAINT FK_PROJECT_BUILDING_PROJECT 
			FOREIGN KEY (ProjectId) REFERENCES dbo.PROJECT(ProjectId),
		CONSTRAINT FK_PROJECT_BUILDING_BUILDING 
			FOREIGN KEY (BuildingId) REFERENCES dbo.BUILDING(BuildingId)
	);
END;

IF OBJECT_ID(N'dbo.BUILDINGCLASS', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.BUILDINGCLASS(
		BuildingClassId INT PRIMARY KEY IDENTITY(1,1),
		ClassCode VARCHAR(10) NOT NULL,
			CONSTRAINT UQ_ClassCode UNIQUE (ClassCode),
		Description NVARCHAR(300) NULL
	);
END;

IF OBJECT_ID(N'dbo.PROJECT_BUILDINGCLASS', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.PROJECT_BUILDINGCLASS(
		ProjectId INT NOT NULL,
		BuildingClassId INT NOT NULL,

		CONSTRAINT PK_PROJECT_BUILDINGCLASS 
			PRIMARY KEY (ProjectId, BuildingClassId),

		CONSTRAINT FK_PROJECT_BUILDINGCLASS_PROJECT 
			FOREIGN KEY (ProjectId) REFERENCES dbo.PROJECT(ProjectId),
		CONSTRAINT FK_PROJECT_BUILDINGCLASS_BUILDINGCLASS 
			FOREIGN KEY (BuildingClassId) REFERENCES dbo.BUILDINGCLASS(BuildingClassId)
	);
END;

IF OBJECT_ID(N'dbo.TECHNICALISSUE', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.TECHNICALISSUE(
		TechnicalIssueId INT PRIMARY KEY IDENTITY(1,1),
		Name NVARCHAR(150) NOT NULL,
			CONSTRAINT UQ_TechnicalIssueName UNIQUE (Name),
		Description NVARCHAR(500) NULL
	);
END;

IF OBJECT_ID(N'dbo.PROJECT_TECHNICALISSUE', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.PROJECT_TECHNICALISSUE(
		ProjectId INT NOT NULL,
		TechnicalIssueId INT NOT NULL,
		CONSTRAINT PK_PROJECT_TECHNICALISSUE 
			PRIMARY KEY (ProjectId, TechnicalIssueId),

		CONSTRAINT FK_PROJECT_TECHNICALISSUE_PROJECT 
			FOREIGN KEY (ProjectId) REFERENCES dbo.PROJECT(ProjectId),
		CONSTRAINT FK_PROJECT_TECHNICALISSUE_TECHNICALISSUE 
			FOREIGN KEY (TechnicalIssueId) REFERENCES dbo.TECHNICALISSUE(TechnicalIssueId)
	);
END;
GO

-- Create a log table for archiving records
IF OBJECT_ID(N'dbo.PROJECT_ARCHIVELOG', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.PROJECT_ARCHIVELOG(
		ProjectArchiveLogId INT IDENTITY(1,1) PRIMARY KEY,
		ProjectId INT NOT NULL,
		OldIsArchived BIT NOT NULL,
		NewIsArchived BIT NOT NULL,
		ChangedAt DATETIME2(0) NOT NULL 
			CONSTRAINT DF_PROJECT_ARCHIVELOG_ChangedAt DEFAULT GETDATE(),
		ChangedBy NVARCHAR(128) NOT NULL 
			CONSTRAINT DF_PROJECT_ARCHIVELOG_ChangedBy DEFAULT ORIGINAL_LOGIN(),

		CONSTRAINT FK_ProjectArchiveLog_Project 
			FOREIGN KEY (ProjectId) REFERENCES dbo.PROJECT(ProjectId)
	);
END;
GO

-- Create a trigger to log changes to the IsArchived column in the PROJECT table
CREATE OR ALTER TRIGGER dbo.trgProjectArchiveLog
ON dbo.PROJECT 
AFTER UPDATE
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO dbo.PROJECT_ARCHIVELOG (ProjectId, OldIsArchived, NewIsArchived)
	SELECT i.ProjectId, d.IsArchived, i.IsArchived
	FROM inserted i
	JOIN deleted d 
		ON i.ProjectId = d.ProjectId
	WHERE i.IsArchived != d.IsArchived;
END;
GO

-- Seed the BUILDINGCLASS table with all NCC 2025 building classes.
USE EurodanDB;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '1a')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('1a', N'Detached houses, townhouses, terrace houses');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '1b')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('1b', N'Small boarding houses, guest houses and certain holiday accommodation');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '2')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('2', N'Apartment buildings');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '3')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('3', N'Hotels, motels, hostels and other residential accommodation');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '4')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('4', N'A single dwelling within a Class 5-9 building');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '5')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('5', N'Offices');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '6')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('6', N'Shops, restaurants, cafés and retail premises');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '7a')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('7a', N'Carparks');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '7b')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('7b', N'Warehouses and storage buildings');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '8')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('8', N'Factories, workshops and laboratories');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '9a')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('9a', N'Health-care buildings');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '9b')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('9b', N'Assembly buildings, schools and public halls');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '9c')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('9c', N'Residential care buildings');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '10a')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('10a', N'Sheds, private garages and carports');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '10b')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('10b', N'Fences, retaining walls, swimming pools and similar structures');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BUILDINGCLASS WHERE ClassCode = '10c')
BEGIN
    INSERT INTO dbo.BUILDINGCLASS (ClassCode, Description)
    VALUES ('10c', N'Private bushfire shelters');
END;
GO


-- Stored procedures
USE EurodanDB;
GO

CREATE OR ALTER PROCEDURE dbo.uspArchiveProject
	@ProjectId INT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	UPDATE dbo.PROJECT
		SET IsArchived = 1
		WHERE ProjectId = @ProjectId;

	IF @@ROWCOUNT = 0
		THROW 50001, 'No project found with the specified ProjectId.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.uspUnarchiveProject
	@ProjectId INT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	UPDATE dbo.PROJECT
		SET IsArchived = 0
		WHERE ProjectId = @ProjectId;

	IF @@ROWCOUNT = 0
		THROW 50001, 'No project found with the specified ProjectId.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.uspInsertProject
	@ProjectNumber NVARCHAR(30),
    @ProjectName NVARCHAR(200),
    @FeeProposalStatus VARCHAR(8),
    @ProjectManager NVARCHAR(100),
    @FeeProposal DECIMAL(10,2),
    @PbdbStatus VARCHAR(13),
    @FserStatus VARCHAR(13),
    @PaymentDueDate DATE,
    @OutstandingAmount DECIMAL(10,2),
    @InvoicedAmount DECIMAL(10,2),
    @BuildingSurveyor NVARCHAR(100),
    @Comments NVARCHAR(MAX),
    @ClientId INT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

    INSERT INTO dbo.PROJECT (ProjectNumber, ProjectName, FeeProposalStatus, 
                             ProjectManager, FeeProposalAmount, PbdbStatus, FserStatus,
                             PaymentDueDate, OutstandingAmount, InvoicedAmount, 
                             BuildingSurveyor, Comments, ClientId)
                     OUTPUT INSERTED.ProjectId
                     Values (@ProjectNumber, @ProjectName, @FeeProposalStatus, 
                             @ProjectManager, @FeeProposal, @PbdbStatus, @FserStatus,
                             @PaymentDueDate, @OutstandingAmount, @InvoicedAmount,
                             @BuildingSurveyor, @Comments, @ClientId);

END;
GO

CREATE OR ALTER PROCEDURE dbo.uspInsertProjectBuilding
    @ProjectId INT,
    @BuildingId INT
AS 
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
    VALUES (@ProjectId, @BuildingId);
END;
GO

CREATE OR ALTER PROCEDURE dbo.uspInsertProjectBuildingClass
    @ProjectId INT,
    @BuildingClassId INT
AS 
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
    VALUES (@ProjectId, @BuildingClassId);
END;
GO

CREATE OR ALTER PROCEDURE dbo.uspInsertProjectTechnicalIssue
    @ProjectId INT,
    @TechnicalIssueId INT
AS 
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
    VALUES (@ProjectId, @TechnicalIssueId);
END;
GO


CREATE OR ALTER PROCEDURE dbo.uspClearProjectAssociations
    @ProjectId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DELETE FROM dbo.PROJECT_BUILDING WHERE ProjectId = @ProjectId;
    DELETE FROM dbo.PROJECT_BUILDINGCLASS WHERE ProjectId = @ProjectId;
    DELETE FROM dbo.PROJECT_TECHNICALISSUE WHERE ProjectId = @ProjectId;
END;
GO


CREATE OR ALTER PROCEDURE dbo.uspUpdateProject
    @ProjectId INT,
    @ProjectNumber NVARCHAR(30),
    @ProjectName NVARCHAR(200),
    @FeeProposalStatus VARCHAR(8),
    @ProjectManager NVARCHAR(100),
    @FeeProposal DECIMAL(10,2),
    @PbdbStatus VARCHAR(13),
    @FserStatus VARCHAR(13),
    @PaymentDueDate DATE,
    @OutstandingAmount DECIMAL(10,2),
    @InvoicedAmount DECIMAL(10,2),
    @BuildingSurveyor NVARCHAR(100),
    @Comments NVARCHAR(MAX),
    @ClientId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    UPDATE dbo.PROJECT
       SET ProjectNumber = @ProjectNumber,
           ProjectName = @ProjectName,
           FeeProposalStatus = @FeeProposalStatus,
           ProjectManager = @ProjectManager,
           FeeProposalAmount = @FeeProposal,
           PbdbStatus = @PbdbStatus,
           FserStatus = @FserStatus,
           PaymentDueDate = @PaymentDueDate,
           OutstandingAmount = @OutstandingAmount,
           InvoicedAmount = @InvoicedAmount,
           BuildingSurveyor = @BuildingSurveyor,
           Comments = @Comments,
           ClientId = @ClientId
       WHERE ProjectId = @ProjectId;

       IF @@ROWCOUNT = 0
           THROW 50001, 'No project found with the specified ProjectId.', 1;
END;
GO

-- Views
USE EurodanDB;
GO

CREATE OR ALTER VIEW dbo.vwProjectBuildings
AS
SELECT pb.ProjectId, b.BuildingId, b.Name, b.Address 
    FROM dbo.BUILDING b
    INNER JOIN dbo.PROJECT_BUILDING pb
       ON b.BuildingId = pb.BuildingId;
GO

CREATE OR ALTER VIEW dbo.vwProjectBuildingClasses
AS
SELECT pbc.ProjectId, bc.BuildingClassId, bc.ClassCode, bc.Description 
    FROM dbo.BUILDINGCLASS bc
    INNER JOIN dbo.PROJECT_BUILDINGCLASS pbc
       ON bc.BuildingClassId = pbc.BuildingClassId;
GO

CREATE OR ALTER VIEW dbo.vwProjectTechnicalIssues
AS
SELECT pti.ProjectId, ti.TechnicalIssueId, ti.Name, ti.Description 
    FROM dbo.TECHNICALISSUE ti
    INNER JOIN dbo.PROJECT_TECHNICALISSUE pti
       ON ti.TechnicalIssueId = pti.TechnicalIssueId;
GO

CREATE OR ALTER VIEW dbo.vwProjects
AS
SELECT ProjectId, ProjectNumber, ProjectName, 
       FeeProposalStatus, ProjectManager, 
       FeeProposalAmount, PbdbStatus, FserStatus,
       PaymentDueDate, OutstandingAmount, InvoicedAmount,
       BuildingSurveyor, Comments, ClientId, IsArchived, CreationDate
FROM dbo.PROJECT;
GO

