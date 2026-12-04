-- Presentation data for Eurodan Fire Engineering.
-- All records are fictional and supplied for demonstrating the application.
-- Names, addresses and contact details are illustrative, not real customer data.
-- Run after 01_FullDatabaseSetup.sql.
--
-- Adds 20 clients, 20 buildings, 20 technical issues and 40 projects.
-- Projects cover 2025-2026; payment due dates also extend into 2027.
-- Amounts represent Australian dollars.
-- Building classes are read from the records already created by script 01.
--
-- Uses explicit values, ordinary inserts and straightforward ID lookups.
-- Existing matching rows are skipped rather than updated.
-- A project and its links are inserted together only when its number is missing.
-- Renaming identifying names or project numbers can cause their originals
-- to be inserted again on a later run.

USE EurodanDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() != N'EurodanDB'
BEGIN
    THROW 50011, 'Select EurodanDB before running this script.', 1;
END;

BEGIN TRY
    BEGIN TRANSACTION;

    -- These class codes are required by the explicit project selections below.
    IF (
        SELECT COUNT(*)
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('1a', '1b', '2', '3', '5', '6',
                            '7a', '7b', '8', '9a', '9b', '9c')
    ) != 12
    BEGIN
        THROW 50012, 'Run script 01, including the building class seed data, first.', 1;
    END;

    -- CLIENTS
    -- Company names identify these presentation clients on subsequent runs.

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Harbourview Developments Pty Ltd')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Harbourview Developments Pty Ltd', N'Alex Morgan',
                N'+61 2 5550 0101', N'alex.morgan@harbourview.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Cedar Grove Homes Pty Ltd')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Cedar Grove Homes Pty Ltd', N'Jamie Parker',
                N'+61 2 5550 0102', N'jamie.parker@cedargrove.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Seabreeze Hospitality Group')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Seabreeze Hospitality Group', N'Taylor Reed',
                N'+61 2 5550 0103', N'taylor.reed@seabreeze.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Westgate Logistics Pty Ltd')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Westgate Logistics Pty Ltd', N'Jordan Lee',
                N'+61 2 5550 0104', N'jordan.lee@westgate.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Westgate Commercial Properties')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Westgate Commercial Properties', N'Casey Wilson',
                N'+61 2 5550 0105', NULL);
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Lakeside Health Group')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Lakeside Health Group', N'Morgan Ellis',
                N'+61 2 5550 0106', N'morgan.ellis@lakesidehealth.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Banksia Early Learning Pty Ltd')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Banksia Early Learning Pty Ltd', N'Riley Brooks',
                N'+61 2 5550 0107', N'riley.brooks@banksialearning.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Riverbend Care Group')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Riverbend Care Group', N'Charlie Adams',
                N'+61 2 5550 0108', N'charlie.adams@riverbendcare.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Harbour Commercial Property')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Harbour Commercial Property', N'Robin Hayes',
                NULL, N'robin.hayes@harbourcommercial.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Wattle Retail Holdings')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Wattle Retail Holdings', N'Avery Bennett',
                N'+61 2 5550 0110', N'avery.bennett@wattleretail.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Hunter Engineering Works')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Hunter Engineering Works', N'Sam Carter',
                N'+61 2 5550 0111', N'sam.carter@hunterengineering.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Belmont Community Association')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Belmont Community Association', N'Harper Mills',
                N'+61 2 5550 0112', NULL);
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Fernleigh Living Pty Ltd')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Fernleigh Living Pty Ltd', N'Drew Collins',
                N'+61 2 5550 0113', N'drew.collins@fernleighliving.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Sandstone Property Group')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Sandstone Property Group', N'Quinn Foster',
                N'+61 2 5550 0114', N'quinn.foster@sandstoneproperty.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Portside Parking Pty Ltd')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Portside Parking Pty Ltd', N'Emery Scott',
                N'+61 2 5550 0115', N'emery.scott@portsideparking.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Maple Street Hospitality')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Maple Street Hospitality', N'Blake Turner',
                NULL, N'blake.turner@maplestreet.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Orchard Asset Management')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Orchard Asset Management', N'Jesse Wright',
                N'+61 2 5550 0117', N'jesse.wright@orchardassets.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Pinecrest Residential Pty Ltd')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Pinecrest Residential Pty Ltd', N'Cameron Bell',
                N'+61 2 5550 0118', N'cameron.bell@pinecrest.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Meadow Food Group')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Meadow Food Group', NULL,
                N'+61 2 5550 0119', N'enquiries@meadowfood.example');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENT WHERE CompanyName = N'Sunset Fabrication Pty Ltd')
    BEGIN
        INSERT INTO dbo.CLIENT (CompanyName, ContactName, Phone, Email)
        VALUES (N'Sunset Fabrication Pty Ltd', N'Rowan Mitchell',
                N'+61 2 5550 0120', NULL);
    END;

    -- BUILDINGS
    -- Match both the building name and address.

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Harbour Point Apartments'
          AND Address = N'18 Mariner Street, Newcastle NSW 2300'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Harbour Point Apartments', N'18 Mariner Street, Newcastle NSW 2300');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Cedar Grove Townhouses'
          AND Address = N'42 Wattle Lane, Maitland NSW 2320'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Cedar Grove Townhouses', N'42 Wattle Lane, Maitland NSW 2320');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Seabreeze Hotel'
          AND Address = N'7 Ocean Parade, Nelson Bay NSW 2315'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Seabreeze Hotel', N'7 Ocean Parade, Nelson Bay NSW 2315');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Westgate Distribution Centre'
          AND Address = N'65 Enterprise Drive, Thornton NSW 2322'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Westgate Distribution Centre', N'65 Enterprise Drive, Thornton NSW 2322');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Westgate Administration Building'
          AND Address = N'67 Enterprise Drive, Thornton NSW 2322'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Westgate Administration Building', N'67 Enterprise Drive, Thornton NSW 2322');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Lakeside Medical Centre'
          AND Address = N'24 Park Road, Warners Bay NSW 2282'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Lakeside Medical Centre', N'24 Park Road, Warners Bay NSW 2282');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Banksia Early Learning Centre'
          AND Address = N'16 Acacia Street, Charlestown NSW 2290'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Banksia Early Learning Centre', N'16 Acacia Street, Charlestown NSW 2290');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Riverbend Aged Care Residence'
          AND Address = N'90 Riverside Drive, Raymond Terrace NSW 2324'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Riverbend Aged Care Residence', N'90 Riverside Drive, Raymond Terrace NSW 2324');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Harbourview Offices'
          AND Address = N'31 King Street, Newcastle NSW 2300'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Harbourview Offices', N'31 King Street, Newcastle NSW 2300');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Wattle Retail Centre'
          AND Address = N'11 Market Road, Glendale NSW 2285'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Wattle Retail Centre', N'11 Market Road, Glendale NSW 2285');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Hunter Engineering Workshop'
          AND Address = N'28 Foundry Road, Tomago NSW 2322'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Hunter Engineering Workshop', N'28 Foundry Road, Tomago NSW 2322');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Belmont Community Hall'
          AND Address = N'6 Albert Street, Belmont NSW 2280'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Belmont Community Hall', N'6 Albert Street, Belmont NSW 2280');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Fernleigh Boarding House'
          AND Address = N'53 Fernleigh Road, Adamstown NSW 2289'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Fernleigh Boarding House', N'53 Fernleigh Road, Adamstown NSW 2289');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Sandstone Apartments'
          AND Address = N'82 Bridge Road, Hamilton NSW 2303'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Sandstone Apartments', N'82 Bridge Road, Hamilton NSW 2303');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Portside Multi-storey Carpark'
          AND Address = N'4 Wharf Road, Newcastle NSW 2300'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Portside Multi-storey Carpark', N'4 Wharf Road, Newcastle NSW 2300');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Maple Street Guesthouse'
          AND Address = N'12 Maple Street, Cessnock NSW 2325'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Maple Street Guesthouse', N'12 Maple Street, Cessnock NSW 2325');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Orchard Storage Shed'
          AND Address = N'9 Orchard Road, Rutherford NSW 2320'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Orchard Storage Shed', N'9 Orchard Road, Rutherford NSW 2320');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Pinecrest Villas'
          AND Address = N'20 Pine Avenue, Wallsend NSW 2287'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Pinecrest Villas', N'20 Pine Avenue, Wallsend NSW 2287');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Meadow Cafe'
          AND Address = N'3 Garden Street, Merewether NSW 2291'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Meadow Cafe', N'3 Garden Street, Merewether NSW 2291');
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.BUILDING
        WHERE Name = N'Sunset Workshop'
          AND Address = N'48 Industrial Road, Cardiff NSW 2285'
    )
    BEGIN
        INSERT INTO dbo.BUILDING (Name, Address)
        VALUES (N'Sunset Workshop', N'48 Industrial Road, Cardiff NSW 2285');
    END;

    -- TECHNICAL ISSUES
    -- Reuse a matching issue rather than creating a duplicate tag.

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Fire resistance levels')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Fire resistance levels',
                N'Assessment of fire resistance for structural and separating elements.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Smoke control')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Smoke control',
                N'Review of measures intended to limit smoke spread.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Exit travel distances')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Exit travel distances',
                N'Assessment of travel distances to required exits.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Exit capacity')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Exit capacity',
                N'Review of exit numbers, widths and occupant capacity.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Accessible evacuation')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Accessible evacuation',
                N'Review of evacuation arrangements for occupants with accessibility needs.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Sprinkler coverage')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Sprinkler coverage',
                N'Review of sprinkler coverage and proposed layout changes.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Hydrant access')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Hydrant access',
                N'Assessment of hydrant locations and access arrangements.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Hose reel coverage')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Hose reel coverage',
                N'Review of hose reel locations and coverage.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Fire compartmentation')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Fire compartmentation',
                N'Review of compartment boundaries and penetrations.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Fire door protection')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Fire door protection',
                N'Review of fire doors and protected openings.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Fire detection and alarms')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Fire detection and alarms',
                N'Assessment of detection and alarm arrangements.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Emergency lighting')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Emergency lighting',
                N'Review of emergency lighting along evacuation routes.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Exit signage')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Exit signage',
                N'Review of exit signs and wayfinding.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'External wall cladding')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'External wall cladding',
                N'Assessment of the proposed external wall system.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Fire brigade access')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Fire brigade access',
                N'Review of emergency vehicle access to the site.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Smoke exhaust')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Smoke exhaust',
                N'Assessment of smoke exhaust arrangements.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Atrium separation')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Atrium separation',
                N'Review of fire and smoke separation around atrium spaces.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Carpark ventilation')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Carpark ventilation',
                N'Review of ventilation arrangements within carpark areas.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Bushfire exposure')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Bushfire exposure',
                N'Review of site exposure and proposed building protection measures.');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.TECHNICALISSUE WHERE Name = N'Hazardous materials storage')
    BEGIN
        INSERT INTO dbo.TECHNICALISSUE (Name, Description)
        VALUES (N'Hazardous materials storage',
                N'Review of storage areas containing hazardous materials.');
    END;

    -- PROJECTS AND THEIR ASSOCIATIONS
    -- This is a single ordinary integer variable, not a table variable.
    -- SCOPE_IDENTITY() supplies the new project's actual database ID.
    DECLARE @ProjectId INT;

    -- Clients and buildings with no project associations remain available
    -- to demonstrate registering, editing and deleting unassociated records.

    -- FE-2025-001: Harbour Point - Initial fire strategy
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2025-001')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2025-001', N'Harbour Point - Initial fire strategy',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Harbourview Developments Pty Ltd'),
            'Approved', N'Kent', 12000.00,
            'Completed', 'Completed', '20250331',
            0.00, 14500.00, N'Oliver Grant',
            N'Final report issued and account settled.',
            1, '20250120'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Harbour Point Apartments'
          AND Address = N'18 Mariner Street, Newcastle NSW 2300';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('2', '7a');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Smoke control',
            N'Exit travel distances',
            N'External wall cladding',
            N'Smoke exhaust'
        );
    END;

    -- FE-2025-002: Cedar Grove - Stage 1 townhouses
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2025-002')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2025-002', N'Cedar Grove - Stage 1 townhouses',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Cedar Grove Homes Pty Ltd'),
            'Approved', N'Kent', NULL,
            'NotApplicable', 'Completed', '20250520',
            0.00, 4800.00, N'Emily Harris',
            N'Earlier project imported from the project register; original proposal amount was not recorded.',
            1, NULL
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Cedar Grove Townhouses'
          AND Address = N'42 Wattle Lane, Maitland NSW 2320';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('1a');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Fire compartmentation',
            N'Fire door protection'
        );
    END;

    -- FE-2025-003: Seabreeze Hotel - Ground floor refurbishment
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2025-003')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2025-003', N'Seabreeze Hotel - Ground floor refurbishment',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Seabreeze Hospitality Group'),
            'Approved', N'Kent', 7800.00,
            'Completed', 'Completed', '20250610',
            0.00, 9200.00, N'Jordan Miles',
            N'Ground floor refurbishment completed. Final report sent to the client.',
            1, '20250408'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Seabreeze Hotel'
          AND Address = N'7 Ocean Parade, Nelson Bay NSW 2315';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('3', '6');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Smoke control',
            N'Exit travel distances',
            N'Exit capacity',
            N'Fire detection and alarms',
            N'Exit signage'
        );
    END;

    -- FE-2025-004: Westgate - Warehouse fitout
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2025-004')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2025-004', N'Westgate - Warehouse fitout',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Westgate Logistics Pty Ltd'),
            'Approved', N'Kent', 6500.00,
            'Completed', 'Completed', '20250711',
            0.00, 7600.00, N'Oliver Grant',
            N'Warehouse and administration areas reviewed together. Project closed.',
            1, '20250501'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Westgate Distribution Centre'
          AND Address = N'65 Enterprise Drive, Thornton NSW 2322';

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Westgate Administration Building'
          AND Address = N'67 Enterprise Drive, Thornton NSW 2322';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('7b', '5');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Sprinkler coverage',
            N'Hydrant access',
            N'Fire brigade access'
        );
    END;

    -- FE-2025-005: Lakeside - Consultation rooms extension
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2025-005')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2025-005', N'Lakeside - Consultation rooms extension',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Lakeside Health Group'),
            'Approved', N'Kent', 5600.00,
            'Completed', 'Completed', '20250821',
            0.00, 6400.00, N'Emily Harris',
            N'Extension assessment completed and final report issued.',
            1, '20250609'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Lakeside Medical Centre'
          AND Address = N'24 Park Road, Warners Bay NSW 2282';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('9a');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Accessible evacuation',
            N'Fire compartmentation',
            N'Emergency lighting'
        );
    END;

    -- FE-2025-006: Banksia - Original centre assessment
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2025-006')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2025-006', N'Banksia - Original centre assessment',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Banksia Early Learning Pty Ltd'),
            'Approved', N'Kent', 4800.00,
            'Completed', 'Completed', '20250909',
            0.00, 5600.00, N'Jordan Miles',
            N'Assessment completed before the centre opened.',
            1, '20250701'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Banksia Early Learning Centre'
          AND Address = N'16 Acacia Street, Charlestown NSW 2290';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('9b');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Exit capacity',
            N'Accessible evacuation',
            N'Fire detection and alarms'
        );
    END;

    -- FE-2025-007: Riverbend - East wing upgrade
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2025-007')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2025-007', N'Riverbend - East wing upgrade',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Riverbend Care Group'),
            'Approved', N'Kent', 13500.00,
            'Completed', 'Completed', '20251002',
            0.00, 15000.00, N'Oliver Grant',
            N'East wing upgrade completed. Account paid in full.',
            1, '20250714'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Riverbend Aged Care Residence'
          AND Address = N'90 Riverside Drive, Raymond Terrace NSW 2324';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('9c');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Fire compartmentation',
            N'Fire door protection',
            N'Fire detection and alarms',
            N'Emergency lighting'
        );
    END;

    -- FE-2025-008: Harbourview - Office tenancy fitout
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2025-008')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2025-008', N'Harbourview - Office tenancy fitout',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Harbour Commercial Property'),
            'Approved', N'Kent', 6000.00,
            'Completed', 'Completed', '20251114',
            0.00, 6900.00, N'Emily Harris',
            N'Completed tenancy fitout imported from the earlier project register.',
            1, NULL
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Harbourview Offices'
          AND Address = N'31 King Street, Newcastle NSW 2300';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('5');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Smoke control',
            N'Exit travel distances',
            N'Exit capacity',
            N'Exit signage'
        );
    END;

    -- FE-2025-009: Wattle - Shopfront alterations
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2025-009')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2025-009', N'Wattle - Shopfront alterations',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Wattle Retail Holdings'),
            'Approved', N'Kent', 3900.00,
            'NotApplicable', 'Completed', '20251204',
            0.00, 4500.00, N'Jordan Miles',
            N'Shopfront alterations reviewed and final report delivered.',
            1, '20251006'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Wattle Retail Centre'
          AND Address = N'11 Market Road, Glendale NSW 2285';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('6');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Exit capacity',
            N'Emergency lighting',
            N'Exit signage'
        );
    END;

    -- FE-2025-010: Hunter - Workshop compliance review
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2025-010')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2025-010', N'Hunter - Workshop compliance review',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Hunter Engineering Works'),
            'Approved', N'Kent', 7200.00,
            'Completed', 'Completed', '20251219',
            0.00, 8100.00, N'Oliver Grant',
            N'Workshop review completed. No further work scheduled.',
            1, '20251020'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Hunter Engineering Workshop'
          AND Address = N'28 Foundry Road, Tomago NSW 2322';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('8');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Sprinkler coverage',
            N'Hydrant access',
            N'Fire brigade access'
        );
    END;

    -- FE-2026-001: Belmont Hall - Community room refurbishment
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-001')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-001', N'Belmont Hall - Community room refurbishment',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Belmont Community Association'),
            'Approved', N'Kent', 5200.00,
            'Completed', 'Completed', '20260401',
            0.00, 6000.00, N'Emily Harris',
            N'Final report issued. Retained as active while the client completes its records.',
            0, '20260210'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Belmont Community Hall'
          AND Address = N'6 Albert Street, Belmont NSW 2280';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('9b');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Exit capacity',
            N'Accessible evacuation',
            N'Emergency lighting',
            N'Exit signage'
        );
    END;

    -- FE-2026-002: Fernleigh - Boarding house alterations
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-002')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-002', N'Fernleigh - Boarding house alterations',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Fernleigh Living Pty Ltd'),
            'Approved', N'Kent', 4400.00,
            'Completed', 'Completed', '20260512',
            0.00, 5000.00, N'Jordan Miles',
            N'Assessment and reporting complete. Awaiting confirmation that no further changes are planned.',
            0, '20260301'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Fernleigh Boarding House'
          AND Address = N'53 Fernleigh Road, Adamstown NSW 2289';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('1b');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Exit travel distances',
            N'Fire compartmentation',
            N'Fire door protection',
            N'Fire detection and alarms'
        );
    END;

    -- FE-2026-003: Sandstone - Basement fire strategy
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-003')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-003', N'Sandstone - Basement fire strategy',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Sandstone Property Group'),
            'Approved', N'Kent', 9800.00,
            'Completed', 'Completed', '20260618',
            0.00, 11200.00, N'Oliver Grant',
            N'Basement assessment completed and fees paid.',
            0, '20260320'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Sandstone Apartments'
          AND Address = N'82 Bridge Road, Hamilton NSW 2303';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('2', '7a');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Smoke control',
            N'Exit travel distances',
            N'Sprinkler coverage',
            N'Smoke exhaust'
        );
    END;

    -- FE-2026-004: Portside - Carpark ventilation review
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-004')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-004', N'Portside - Carpark ventilation review',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Portside Parking Pty Ltd'),
            'Approved', N'Kent', 8500.00,
            'Completed', 'Completed', '20260724',
            0.00, 9700.00, N'Emily Harris',
            N'Final report supplied to the parking operator.',
            0, '20260415'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Portside Multi-storey Carpark'
          AND Address = N'4 Wharf Road, Newcastle NSW 2300';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('7a');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Smoke control',
            N'Sprinkler coverage',
            N'Fire brigade access',
            N'Smoke exhaust'
        );
    END;

    -- FE-2026-005: Maple Street - Guesthouse extension
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-005')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-005', N'Maple Street - Guesthouse extension',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Maple Street Hospitality'),
            'Approved', N'Kent', 4600.00,
            'NotApplicable', 'Completed', '20260811',
            0.00, 5300.00, N'Jordan Miles',
            N'Extension assessment complete. Client has paid the final invoice.',
            0, '20260504'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Maple Street Guesthouse'
          AND Address = N'12 Maple Street, Cessnock NSW 2325';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('1b');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Exit capacity',
            N'Fire compartmentation',
            N'Fire door protection'
        );
    END;

    -- FE-2026-006: Harbour Point - Stage 2 apartment layout
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-006')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-006', N'Harbour Point - Stage 2 apartment layout',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Harbourview Developments Pty Ltd'),
            'Approved', N'Kent', 11250.50,
            'Completed', 'NotCompleted', '20261120',
            5250.50, 13250.50, N'Oliver Grant',
            N'Revised apartment layout received. Draft report issued; balance remains outstanding.',
            0, '20260706'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Harbour Point Apartments'
          AND Address = N'18 Mariner Street, Newcastle NSW 2300';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('2', '7a');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Exit capacity',
            N'Fire compartmentation'
        );
    END;

    -- FE-2026-007: Cedar Grove - Stage 2 housing
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-007')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-007', N'Cedar Grove - Stage 2 housing',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Cedar Grove Homes Pty Ltd'),
            'Approved', N'Kent', 5100.00,
            'NotApplicable', 'NotCompleted', '20261211',
            2950.00, 5900.00, N'Emily Harris',
            N'Updated drawings received for the second townhouse stage.',
            0, '20260722'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Cedar Grove Townhouses'
          AND Address = N'42 Wattle Lane, Maitland NSW 2320';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('1a');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Fire compartmentation'
        );
    END;

    -- FE-2026-008: Seabreeze Hotel - Restaurant upgrade
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-008')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-008', N'Seabreeze Hotel - Restaurant upgrade',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Seabreeze Hospitality Group'),
            'Approved', N'Kent', 6800.00,
            'Completed', 'NotCompleted', '20261218',
            7900.00, 7900.00, N'Jordan Miles',
            N'Restaurant layout under review. Awaiting the revised kitchen drawings.',
            0, '20260805'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Seabreeze Hotel'
          AND Address = N'7 Ocean Parade, Nelson Bay NSW 2315';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('3', '6');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Smoke control',
            N'Exit capacity',
            N'Fire detection and alarms',
            N'Exit signage'
        );
    END;

    -- FE-2026-009: Westgate - Warehouse expansion
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-009')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-009', N'Westgate - Warehouse expansion',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Westgate Logistics Pty Ltd'),
            'Approved', N'Kent', 14200.00,
            'Completed', 'NotCompleted', '20261221',
            8250.00, 16500.00, N'Oliver Grant',
            N'Expansion includes the warehouse and administration building. First payment received.',
            0, '20260817'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Westgate Distribution Centre'
          AND Address = N'65 Enterprise Drive, Thornton NSW 2322';

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Westgate Administration Building'
          AND Address = N'67 Enterprise Drive, Thornton NSW 2322';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('7b', '5');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Sprinkler coverage',
            N'Hydrant access',
            N'Fire brigade access'
        );
    END;

    -- FE-2026-010: Westgate - Administration entry review
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-010')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-010', N'Westgate - Administration entry review',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Westgate Commercial Properties'),
            'Approved', N'Kent', 3200.00,
            'NotApplicable', 'Completed', '20261102',
            0.00, 3600.00, N'Emily Harris',
            N'Entry review complete. Client may request a further tenancy assessment.',
            0, '20260831'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Westgate Administration Building'
          AND Address = N'67 Enterprise Drive, Thornton NSW 2322';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('5');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Accessible evacuation',
            N'Exit signage'
        );
    END;

    -- FE-2026-011: Lakeside - Day procedure suite
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-011')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-011', N'Lakeside - Day procedure suite',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Lakeside Health Group'),
            'Approved', N'Kent', 16500.00,
            'NotCompleted', 'NotCompleted', '20270115',
            19000.00, 19000.00, N'Jordan Miles',
            N'Consultation with the design team is ongoing. The invoice has been issued.',
            0, '20260909'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Lakeside Medical Centre'
          AND Address = N'24 Park Road, Warners Bay NSW 2282';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('9a');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Smoke control',
            N'Accessible evacuation',
            N'Fire compartmentation',
            N'Fire door protection'
        );
    END;

    -- FE-2026-012: Banksia - Additional playroom
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-012')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-012', N'Banksia - Additional playroom',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Banksia Early Learning Pty Ltd'),
            'Approved', N'Kent', 5700.00,
            'Completed', 'NotCompleted', '20261204',
            3250.00, 6500.00, N'Oliver Grant',
            N'Additional playroom included in the assessment. Final report being prepared.',
            0, '20260916'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Banksia Early Learning Centre'
          AND Address = N'16 Acacia Street, Charlestown NSW 2290';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('9b');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Exit capacity',
            N'Accessible evacuation',
            N'Fire detection and alarms'
        );
    END;

    -- FE-2026-013: Riverbend - West wing refurbishment
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-013')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-013', N'Riverbend - West wing refurbishment',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Riverbend Care Group'),
            'Approved', N'Kent', 13800.00,
            'NotCompleted', 'NotCompleted', '20270108',
            15800.00, 15800.00, N'Emily Harris',
            N'Staged refurbishment requires coordination with the care operator.',
            0, '20260921'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Riverbend Aged Care Residence'
          AND Address = N'90 Riverside Drive, Raymond Terrace NSW 2324';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('9c');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Fire compartmentation',
            N'Fire door protection',
            N'Fire detection and alarms',
            N'Emergency lighting'
        );
    END;

    -- FE-2026-014: Harbourview - Level 3 tenancy
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-014')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-014', N'Harbourview - Level 3 tenancy',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Harbour Commercial Property'),
            'Approved', N'Kent', 4900.00,
            'Completed', 'NotCompleted', '20261214',
            2800.00, 5600.00, N'Jordan Miles',
            N'Half of the invoiced amount has been paid. Awaiting the final tenancy layout.',
            0, '20261001'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Harbourview Offices'
          AND Address = N'31 King Street, Newcastle NSW 2300';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('5');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Exit capacity',
            N'Emergency lighting'
        );
    END;

    -- FE-2026-015: Wattle - Food court alterations
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-015')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-015', N'Wattle - Food court alterations',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Wattle Retail Holdings'),
            'Approved', N'Kent', 7700.00,
            'NotCompleted', 'NotCompleted', '20261228',
            8900.00, 8900.00, N'Oliver Grant',
            N'Food court assessment includes changes to smoke exhaust and occupant numbers.',
            0, '20261007'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Wattle Retail Centre'
          AND Address = N'11 Market Road, Glendale NSW 2285';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('6');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Smoke control',
            N'Exit capacity',
            N'Sprinkler coverage',
            N'Smoke exhaust'
        );
    END;

    -- FE-2026-016: Hunter - Workshop mezzanine
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-016')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-016', N'Hunter - Workshop mezzanine',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Hunter Engineering Works'),
            'Approved', N'Kent', 9200.00,
            'Completed', 'NotCompleted', '20270122',
            5300.00, 10600.00, N'Emily Harris',
            N'Mezzanine design under review. Structural drawings are still being coordinated.',
            0, '20261015'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Hunter Engineering Workshop'
          AND Address = N'28 Foundry Road, Tomago NSW 2322';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('8');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Exit travel distances',
            N'Sprinkler coverage',
            N'Hydrant access'
        );
    END;

    -- FE-2026-017: Belmont Hall - Evening events layout
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-017')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-017', N'Belmont Hall - Evening events layout',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Belmont Community Association'),
            'Approved', N'Kent', 3500.00,
            'NotApplicable', 'NotCompleted', '20261209',
            3900.00, 3900.00, N'Jordan Miles',
            N'Review of the proposed evening event seating layout.',
            0, '20261021'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Belmont Community Hall'
          AND Address = N'6 Albert Street, Belmont NSW 2280';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('9b');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Exit capacity',
            N'Emergency lighting',
            N'Exit signage'
        );
    END;

    -- FE-2026-018: Fernleigh - Fire door upgrades
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-018')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-018', N'Fernleigh - Fire door upgrades',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Fernleigh Living Pty Ltd'),
            'Approved', N'Kent', 3100.00,
            'NotApplicable', 'NotCompleted', '20261216',
            1750.00, 3500.00, N'Oliver Grant',
            N'Door schedule received. Awaiting confirmation of the proposed replacement products.',
            0, '20261028'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Fernleigh Boarding House'
          AND Address = N'53 Fernleigh Road, Adamstown NSW 2289';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('1b');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Fire compartmentation',
            N'Fire door protection'
        );
    END;

    -- FE-2026-019: Sandstone - External wall review
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-019')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-019', N'Sandstone - External wall review',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Sandstone Property Group'),
            'Approved', N'Kent', 12500.00,
            'NotCompleted', 'NotCompleted', '20270129',
            14000.00, 14000.00, N'Emily Harris',
            N'External wall information requested from the building manager.',
            0, '20261102'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Sandstone Apartments'
          AND Address = N'82 Bridge Road, Hamilton NSW 2303';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('2');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire resistance levels',
            N'Fire compartmentation',
            N'External wall cladding'
        );
    END;

    -- FE-2026-020: Portside - Exit signage upgrades
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-020')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-020', N'Portside - Exit signage upgrades',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Portside Parking Pty Ltd'),
            'Approved', N'Kent', 2800.00,
            'NotApplicable', 'Completed', '20261130',
            0.00, 3200.00, N'Jordan Miles',
            N'Signage review complete and invoice paid. Awaiting client close-out.',
            0, '20261105'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Portside Multi-storey Carpark'
          AND Address = N'4 Wharf Road, Newcastle NSW 2300';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('7a');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Emergency lighting',
            N'Exit signage'
        );
    END;

    -- FE-2026-021: Maple Street - Fire alarm upgrade
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-021')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-021', N'Maple Street - Fire alarm upgrade',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Maple Street Hospitality'),
            'Approved', N'Kent', 3900.00,
            'NotApplicable', 'NotCompleted', '20270112',
            4400.00, 4400.00, N'Oliver Grant',
            N'Proposed alarm layout received for review.',
            0, '20261109'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Maple Street Guesthouse'
          AND Address = N'12 Maple Street, Cessnock NSW 2325';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('1b');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Fire detection and alarms',
            N'Emergency lighting',
            N'Exit signage'
        );
    END;

    -- FE-2026-022: Harbour Point - Ground floor retail tenancy
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-022')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-022', N'Harbour Point - Ground floor retail tenancy',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Harbourview Developments Pty Ltd'),
            'Approved', N'Kent', 6000.00,
            'NotCompleted', NULL, NULL,
            NULL, NULL, N'Emily Harris',
            N'Proposal accepted. Waiting for the coordinated retail tenancy drawings.',
            0, '20261112'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Harbour Point Apartments'
          AND Address = N'18 Mariner Street, Newcastle NSW 2300';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('2', '6');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Exit capacity',
            N'Fire compartmentation'
        );
    END;

    -- FE-2026-023: Cedar Grove - New housing stage
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-023')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-023', N'Cedar Grove - New housing stage',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Cedar Grove Homes Pty Ltd'),
            'Pending', N'Kent', 6400.00,
            NULL, NULL, NULL,
            NULL, NULL, NULL,
            N'Fee proposal sent. Awaiting client acceptance and the final scope.',
            0, '20261116'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Cedar Grove Townhouses'
          AND Address = N'42 Wattle Lane, Maitland NSW 2320';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('1a');

        -- Technical issues will be selected once the scope is clearer.
    END;

    -- FE-2026-024: Seabreeze Hotel - Conference suite
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-024')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-024', N'Seabreeze Hotel - Conference suite',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Seabreeze Hospitality Group'),
            'Pending', N'Kent', 9600.00,
            NULL, NULL, NULL,
            NULL, NULL, N'Jordan Miles',
            N'Proposal being considered by the hotel operator.',
            0, '20261118'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Seabreeze Hotel'
          AND Address = N'7 Ocean Parade, Nelson Bay NSW 2315';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('3', '9b');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Smoke control',
            N'Exit travel distances',
            N'Exit capacity'
        );
    END;

    -- FE-2026-025: Westgate - Temporary office arrangements
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-025')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-025', N'Westgate - Temporary office arrangements',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Westgate Logistics Pty Ltd'),
            'Pending', N'Kent', NULL,
            NULL, 'NotApplicable', NULL,
            NULL, NULL, NULL,
            N'Initial enquiry received. Scope and fee proposal are being prepared.',
            0, '20261120'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Westgate Distribution Centre'
          AND Address = N'65 Enterprise Drive, Thornton NSW 2322';

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Westgate Administration Building'
          AND Address = N'67 Enterprise Drive, Thornton NSW 2322';

        -- No building classes have been selected yet.

        -- Technical issues will be selected once the scope is clearer.
    END;

    -- FE-2026-026: Lakeside - Staff accommodation review
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-026')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-026', N'Lakeside - Staff accommodation review',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Lakeside Health Group'),
            'Approved', N'Kent', 7300.00,
            'NotCompleted', 'NotCompleted', NULL,
            NULL, NULL, N'Oliver Grant',
            N'Client has accepted the proposal. Initial assessment is underway.',
            0, '20261123'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Lakeside Medical Centre'
          AND Address = N'24 Park Road, Warners Bay NSW 2282';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('9a', '3');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Accessible evacuation',
            N'Fire compartmentation'
        );
    END;

    -- FE-2026-027: Banksia - Centre capacity review
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-027')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-027', N'Banksia - Centre capacity review',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Banksia Early Learning Pty Ltd'),
            'Pending', N'Kent', NULL,
            NULL, NULL, NULL,
            NULL, NULL, NULL,
            NULL,
            0, '20261125'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Banksia Early Learning Centre'
          AND Address = N'16 Acacia Street, Charlestown NSW 2290';

        -- No building classes have been selected yet.

        -- Technical issues will be selected once the scope is clearer.
    END;

    -- FE-2026-028: Riverbend - Courtyard enclosure
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-028')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-028', N'Riverbend - Courtyard enclosure',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Riverbend Care Group'),
            'Approved', N'Kent', 8700.00,
            'NotCompleted', NULL, NULL,
            NULL, NULL, N'Emily Harris',
            N'Architectural concept received. Design discussion to be arranged.',
            0, '20261127'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Riverbend Aged Care Residence'
          AND Address = N'90 Riverside Drive, Raymond Terrace NSW 2324';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('9c');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Smoke control',
            N'Exit travel distances',
            N'Accessible evacuation'
        );
    END;

    -- FE-2026-029: Harbourview - Ground floor cafe
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-029')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-029', N'Harbourview - Ground floor cafe',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Harbour Commercial Property'),
            'Pending', N'Kent', 4500.00,
            'NotApplicable', NULL, NULL,
            NULL, NULL, NULL,
            N'Awaiting acceptance of the fee proposal for the cafe tenancy.',
            0, '20261201'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Harbourview Offices'
          AND Address = N'31 King Street, Newcastle NSW 2300';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('5', '6');

        INSERT INTO dbo.PROJECT_TECHNICALISSUE (ProjectId, TechnicalIssueId)
        SELECT @ProjectId, TechnicalIssueId
        FROM dbo.TECHNICALISSUE
        WHERE Name IN (
            N'Exit travel distances',
            N'Exit capacity',
            N'Smoke exhaust'
        );
    END;

    -- FE-2026-030: Wattle - New retail tenancy
    IF NOT EXISTS (SELECT 1 FROM dbo.PROJECT WHERE ProjectNumber = N'FE-2026-030')
    BEGIN
        INSERT INTO dbo.PROJECT
        (
            ProjectNumber, ProjectName, ClientId,
            FeeProposalStatus, ProjectManager, FeeProposalAmount,
            PbdbStatus, FserStatus, PaymentDueDate,
            OutstandingAmount, InvoicedAmount, BuildingSurveyor,
            Comments, IsArchived, CreationDate
        )
        VALUES
        (
            N'FE-2026-030', N'Wattle - New retail tenancy',
            (SELECT ClientId FROM dbo.CLIENT
             WHERE CompanyName = N'Wattle Retail Holdings'),
            'Pending', N'Kent', 5200.00,
            NULL, NULL, NULL,
            NULL, NULL, NULL,
            N'New tenancy enquiry received. Detailed drawings have not yet been supplied.',
            0, '20261203'
        );

        SET @ProjectId = SCOPE_IDENTITY();

        INSERT INTO dbo.PROJECT_BUILDING (ProjectId, BuildingId)
        SELECT @ProjectId, BuildingId
        FROM dbo.BUILDING
        WHERE Name = N'Wattle Retail Centre'
          AND Address = N'11 Market Road, Glendale NSW 2285';

        INSERT INTO dbo.PROJECT_BUILDINGCLASS (ProjectId, BuildingClassId)
        SELECT @ProjectId, BuildingClassId
        FROM dbo.BUILDINGCLASS
        WHERE ClassCode IN ('6');

        -- Technical issues will be selected once the scope is clearer.
    END;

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

-- On an otherwise empty database, expect 20 clients, 20 buildings,
-- 20 technical issues, 40 projects and the 16 existing building classes.
SELECT COUNT(*) AS ClientCount FROM dbo.CLIENT;
SELECT COUNT(*) AS BuildingCount FROM dbo.BUILDING;
SELECT COUNT(*) AS TechnicalIssueCount FROM dbo.TECHNICALISSUE;
SELECT COUNT(*) AS ProjectCount FROM dbo.PROJECT;
SELECT COUNT(*) AS BuildingClassCount FROM dbo.BUILDINGCLASS;
GO

