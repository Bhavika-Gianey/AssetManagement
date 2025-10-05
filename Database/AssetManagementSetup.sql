-- Asset Management Database Setup Script
-- This script creates the database schema and inserts sample data
-- Run this script if you prefer SQL setup over Entity Framework migrations

USE master;
GO

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AssetManagementDb')
BEGIN
    CREATE DATABASE AssetManagementDb;
END
GO

USE AssetManagementDb;
GO

-- Create Employees table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Employees]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Employees] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [Department] nvarchar(50) NOT NULL,
        [Email] nvarchar(100) NOT NULL,
        [PhoneNumber] nvarchar(20) NOT NULL,
        [Designation] nvarchar(50) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_Employees] PRIMARY KEY ([Id]),
        CONSTRAINT [IX_Employees_Email] UNIQUE NONCLUSTERED ([Email])
    );
END
GO

-- Create Assets table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Assets]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Assets] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [AssetName] nvarchar(100) NOT NULL,
        [AssetType] nvarchar(50) NOT NULL,
        [MakeModel] nvarchar(100) NOT NULL,
        [SerialNumber] nvarchar(100) NOT NULL,
        [PurchaseDate] datetime2 NULL,
        [WarrantyExpiryDate] datetime2 NULL,
        [Condition] int NOT NULL,
        [Status] int NOT NULL,
        [IsSpare] bit NOT NULL,
        [Specifications] nvarchar(500) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_Assets] PRIMARY KEY ([Id])
    );
    
    CREATE INDEX [IX_Assets_SerialNumber] ON [Assets] ([SerialNumber]);
END
GO

-- Create AssetAssignments table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AssetAssignments]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AssetAssignments] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [AssetId] int NOT NULL,
        [EmployeeId] int NOT NULL,
        [AssignedDate] datetime2 NOT NULL,
        [ReturnedDate] datetime2 NULL,
        [Notes] nvarchar(500) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_AssetAssignments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AssetAssignments_Assets_AssetId] FOREIGN KEY ([AssetId]) REFERENCES [Assets] ([Id]),
        CONSTRAINT [FK_AssetAssignments_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id])
    );
    
    CREATE INDEX [IX_AssetAssignments_AssetId] ON [AssetAssignments] ([AssetId]);
    CREATE INDEX [IX_AssetAssignments_EmployeeId] ON [AssetAssignments] ([EmployeeId]);
END
GO

-- Insert sample employees
IF NOT EXISTS (SELECT 1 FROM [Employees])
BEGIN
    SET IDENTITY_INSERT [Employees] ON;
    
    INSERT INTO [Employees] ([Id], [FullName], [Department], [Email], [PhoneNumber], [Designation], [Status], [CreatedDate])
    VALUES 
        (1, N'John Smith', N'IT', N'john.smith@company.com', N'+1-555-0101', N'Software Developer', 1, GETDATE()),
        (2, N'Sarah Johnson', N'HR', N'sarah.johnson@company.com', N'+1-555-0102', N'HR Manager', 1, GETDATE()),
        (3, N'Mike Davis', N'Finance', N'mike.davis@company.com', N'+1-555-0103', N'Financial Analyst', 1, GETDATE()),
        (4, N'Lisa Wilson', N'IT', N'lisa.wilson@company.com', N'+1-555-0104', N'System Administrator', 0, GETDATE());
    
    SET IDENTITY_INSERT [Employees] OFF;
END
GO

-- Insert sample assets
IF NOT EXISTS (SELECT 1 FROM [Assets])
BEGIN
    SET IDENTITY_INSERT [Assets] ON;
    
    INSERT INTO [Assets] ([Id], [AssetName], [AssetType], [MakeModel], [SerialNumber], [PurchaseDate], [WarrantyExpiryDate], [Condition], [Status], [IsSpare], [Specifications], [CreatedDate], [UpdatedDate])
    VALUES 
        (1, N'Dell Laptop OptiPlex 7090', N'Laptop', N'Dell OptiPlex 7090', N'DL001234', DATEADD(YEAR, -1, GETDATE()), DATEADD(YEAR, 2, GETDATE()), 2, 2, 0, N'Intel i7, 16GB RAM, 512GB SSD', DATEADD(YEAR, -1, GETDATE()), GETDATE()),
        (2, N'HP Monitor 24 inch', N'Monitor', N'HP E24 G4', N'HP001456', DATEADD(MONTH, -8, GETDATE()), DATEADD(YEAR, 1, GETDATE()), 1, 1, 0, N'24-inch Full HD, IPS Panel', DATEADD(MONTH, -8, GETDATE()), GETDATE()),
        (3, N'Wireless Mouse', N'Peripheral', N'Logitech MX Master 3', N'LG003789', DATEADD(MONTH, -6, GETDATE()), DATEADD(MONTH, 18, GETDATE()), 2, 1, 1, N'Wireless, Ergonomic Design', DATEADD(MONTH, -6, GETDATE()), GETDATE()),
        (4, N'MacBook Pro M2', N'Laptop', N'Apple MacBook Pro 14-inch', N'AP004512', DATEADD(MONTH, -3, GETDATE()), DATEADD(MONTH, 21, GETDATE()), 1, 3, 0, N'M2 Chip, 16GB RAM, 1TB SSD', DATEADD(MONTH, -3, GETDATE()), GETDATE()),
        (5, N'Office Chair', N'Furniture', N'Herman Miller Aeron', N'HM005678', DATEADD(YEAR, -2, GETDATE()), DATEADD(MONTH, -6, GETDATE()), 3, 4, 0, N'Ergonomic, Mesh Back, Size B', DATEADD(YEAR, -2, GETDATE()), GETDATE());
    
    SET IDENTITY_INSERT [Assets] OFF;
END
GO

-- Insert sample asset assignments
IF NOT EXISTS (SELECT 1 FROM [AssetAssignments])
BEGIN
    SET IDENTITY_INSERT [AssetAssignments] ON;
    
    INSERT INTO [AssetAssignments] ([Id], [AssetId], [EmployeeId], [AssignedDate], [ReturnedDate], [Notes], [IsActive], [CreatedDate])
    VALUES 
        (1, 1, 1, DATEADD(MONTH, -2, GETDATE()), NULL, N'Primary work laptop for development tasks', 1, DATEADD(MONTH, -2, GETDATE())),
        (2, 4, 2, DATEADD(MONTH, -1, GETDATE()), DATEADD(DAY, -5, GETDATE()), N'Temporary assignment for project work', 0, DATEADD(MONTH, -1, GETDATE()));
    
    SET IDENTITY_INSERT [AssetAssignments] OFF;
END
GO

-- Create a view for asset summary (useful for reporting)
IF NOT EXISTS (SELECT * FROM sys.views WHERE object_id = OBJECT_ID(N'[dbo].[AssetSummaryView]'))
BEGIN
    EXEC('
    CREATE VIEW [dbo].[AssetSummaryView]
    AS
    SELECT 
        a.[Id],
        a.[AssetName],
        a.[AssetType],
        a.[SerialNumber],
        a.[Status],
        a.[Condition],
        a.[IsSpare],
        a.[PurchaseDate],
        a.[WarrantyExpiryDate],
        CASE 
            WHEN a.[WarrantyExpiryDate] IS NOT NULL AND a.[WarrantyExpiryDate] <= DATEADD(DAY, 30, GETDATE()) 
            THEN 1 
            ELSE 0 
        END AS [WarrantyExpiringSoon],
        aa.[EmployeeId] AS [CurrentAssigneeId],
        e.[FullName] AS [CurrentAssigneeName],
        aa.[AssignedDate] AS [CurrentAssignmentDate]
    FROM [Assets] a
    LEFT JOIN [AssetAssignments] aa ON a.[Id] = aa.[AssetId] AND aa.[IsActive] = 1
    LEFT JOIN [Employees] e ON aa.[EmployeeId] = e.[Id]
    ')
END
GO

-- Create stored procedures for common operations

-- Procedure to get dashboard statistics
IF NOT EXISTS (SELECT * FROM sys.procedures WHERE object_id = OBJECT_ID(N'[dbo].[GetDashboardStats]'))
BEGIN
    EXEC('
    CREATE PROCEDURE [dbo].[GetDashboardStats]
    AS
    BEGIN
        SELECT 
            COUNT(*) as TotalAssets,
            SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END) as AvailableAssets,
            SUM(CASE WHEN Status = 2 THEN 1 ELSE 0 END) as AssignedAssets,
            SUM(CASE WHEN Status = 3 THEN 1 ELSE 0 END) as UnderRepairAssets,
            SUM(CASE WHEN Status = 4 THEN 1 ELSE 0 END) as RetiredAssets,
            SUM(CASE WHEN IsSpare = 1 THEN 1 ELSE 0 END) as SpareAssets
        FROM Assets;
        
        -- Assets by type
        SELECT AssetType, COUNT(*) as Count
        FROM Assets
        GROUP BY AssetType
        ORDER BY Count DESC;
        
        -- Warranty expiring soon
        SELECT *
        FROM Assets
        WHERE WarrantyExpiryDate IS NOT NULL 
        AND WarrantyExpiryDate <= DATEADD(DAY, 30, GETDATE())
        AND Status != 4
        ORDER BY WarrantyExpiryDate;
    END
    ')
END
GO

-- Procedure to assign an asset
IF NOT EXISTS (SELECT * FROM sys.procedures WHERE object_id = OBJECT_ID(N'[dbo].[AssignAsset]'))
BEGIN
    EXEC('
    CREATE PROCEDURE [dbo].[AssignAsset]
        @AssetId int,
        @EmployeeId int,
        @Notes nvarchar(500) = ''''
    AS
    BEGIN
        SET NOCOUNT ON;
        
        BEGIN TRY
            BEGIN TRANSACTION;
            
            -- Check if asset is available
            IF NOT EXISTS (SELECT 1 FROM Assets WHERE Id = @AssetId AND Status = 1)
            BEGIN
                RAISERROR(''Asset is not available for assignment'', 16, 1);
                RETURN;
            END
            
            -- Check if employee is active
            IF NOT EXISTS (SELECT 1 FROM Employees WHERE Id = @EmployeeId AND Status = 1)
            BEGIN
                RAISERROR(''Employee is not active'', 16, 1);
                RETURN;
            END
            
            -- Create assignment record
            INSERT INTO AssetAssignments (AssetId, EmployeeId, AssignedDate, Notes, IsActive, CreatedDate)
            VALUES (@AssetId, @EmployeeId, GETDATE(), @Notes, 1, GETDATE());
            
            -- Update asset status
            UPDATE Assets 
            SET Status = 2, UpdatedDate = GETDATE()
            WHERE Id = @AssetId;
            
            COMMIT TRANSACTION;
            SELECT 1 as Success;
        END TRY
        BEGIN CATCH
            ROLLBACK TRANSACTION;
            SELECT 0 as Success, ERROR_MESSAGE() as ErrorMessage;
        END CATCH
    END
    ')
END
GO

-- Procedure to return an asset
IF NOT EXISTS (SELECT * FROM sys.procedures WHERE object_id = OBJECT_ID(N'[dbo].[ReturnAsset]'))
BEGIN
    EXEC('
    CREATE PROCEDURE [dbo].[ReturnAsset]
        @AssetId int,
        @Notes nvarchar(500) = ''''
    AS
    BEGIN
        SET NOCOUNT ON;
        
        BEGIN TRY
            BEGIN TRANSACTION;
            
            -- Check if asset is currently assigned
            IF NOT EXISTS (SELECT 1 FROM AssetAssignments WHERE AssetId = @AssetId AND IsActive = 1)
            BEGIN
                RAISERROR(''Asset is not currently assigned'', 16, 1);
                RETURN;
            END
            
            -- Update assignment record
            UPDATE AssetAssignments 
            SET ReturnedDate = GETDATE(), IsActive = 0,
                Notes = CASE 
                    WHEN @Notes != '''' THEN Notes + '' | Return notes: '' + @Notes
                    ELSE Notes
                END
            WHERE AssetId = @AssetId AND IsActive = 1;
            
            -- Update asset status
            UPDATE Assets 
            SET Status = 1, UpdatedDate = GETDATE()
            WHERE Id = @AssetId;
            
            COMMIT TRANSACTION;
            SELECT 1 as Success;
        END TRY
        BEGIN CATCH
            ROLLBACK TRANSACTION;
            SELECT 0 as Success, ERROR_MESSAGE() as ErrorMessage;
        END CATCH
    END
    ')
END
GO

PRINT 'Asset Management Database setup completed successfully!';
PRINT 'Sample data has been inserted.';
PRINT 'You can now run the Asset Management application.';
GO