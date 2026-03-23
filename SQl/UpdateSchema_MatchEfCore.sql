-- UpdateSchema_MatchEfCore.sql
-- Idempotent migration script to align existing LibraryMngt database with EF Core model
-- Run on the LibraryMngt database (Azure SQL). This script is safe to re-run.

SET XACT_ABORT ON;
GO

IF DB_ID(N'LibraryMngt') IS NOT NULL
BEGIN
    USE [LibraryMngt];
END
GO

PRINT 'Starting schema alignment...';

BEGIN TRANSACTION;
BEGIN TRY

-- 1) Ensure Roles.RoleName is NVARCHAR(50) NOT NULL
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Roles' AND COLUMN_NAME = 'RoleName')
BEGIN
    DECLARE @roles_len int = (SELECT CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Roles' AND COLUMN_NAME = 'RoleName');
    IF @roles_len IS NULL OR @roles_len <> 50
    BEGIN
        PRINT 'Altering Roles.RoleName to NVARCHAR(50) NOT NULL';
        ALTER TABLE dbo.Roles ALTER COLUMN RoleName NVARCHAR(50) NOT NULL;
    END
END

-- 2) Add Accounts.Status NVARCHAR(20) NOT NULL DEFAULT 'Active' if not exists
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Accounts') AND name = 'Status')
BEGIN
    PRINT 'Adding Accounts.Status column';
    ALTER TABLE dbo.Accounts ADD Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Accounts_Status DEFAULT ('Active');
END
ELSE
BEGIN
    -- Ensure max length is 20
    DECLARE @acc_status_len int = (SELECT CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Accounts' AND COLUMN_NAME = 'Status');
    IF @acc_status_len IS NULL OR @acc_status_len <> 20
    BEGIN
        PRINT 'Altering Accounts.Status to NVARCHAR(20) NULL then back to NOT NULL with default';
        ALTER TABLE dbo.Accounts ALTER COLUMN Status NVARCHAR(20) NULL;
        -- set default on existing NULLs
        UPDATE dbo.Accounts SET Status = 'Active' WHERE Status IS NULL;
        ALTER TABLE dbo.Accounts ALTER COLUMN Status NVARCHAR(20) NOT NULL;
        -- add default constraint if missing
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id WHERE OBJECT_NAME(c.object_id) = 'Accounts' AND c.name = 'Status')
        BEGIN
            ALTER TABLE dbo.Accounts ADD CONSTRAINT DF_Accounts_Status DEFAULT ('Active') FOR Status;
        END
    END
END

-- 3) Ensure Users.UserType is NVARCHAR(20) NULL
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'UserType')
BEGIN
    DECLARE @usertype_len int = (SELECT CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'UserType');
    IF @usertype_len IS NULL OR @usertype_len <> 20
    BEGIN
        PRINT 'Altering Users.UserType to NVARCHAR(20) NULL';
        ALTER TABLE dbo.Users ALTER COLUMN UserType NVARCHAR(20) NULL;
    END
END
ELSE
BEGIN
    PRINT 'Adding Users.UserType column as NVARCHAR(20) NULL';
    ALTER TABLE dbo.Users ADD UserType NVARCHAR(20) NULL;
END

-- 4) Add foreign key from Users.Username -> Accounts.Username if possible
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Users_Accounts_Username')
BEGIN
    -- ensure referential integrity holds (no orphan Users)
    IF EXISTS (SELECT 1 FROM dbo.Users u LEFT JOIN dbo.Accounts a ON u.Username = a.Username WHERE a.Username IS NULL)
    BEGIN
        PRINT 'Cannot add FK FK_Users_Accounts_Username: there are Users rows without matching Accounts. Please resolve or drop those rows before adding FK.';
    END
    ELSE
    BEGIN
        PRINT 'Adding foreign key FK_Users_Accounts_Username (Users.Username -> Accounts.Username)';
        ALTER TABLE dbo.Users ADD CONSTRAINT FK_Users_Accounts_Username FOREIGN KEY (Username) REFERENCES dbo.Accounts(Username);
    END
END
ELSE
BEGIN
    PRINT 'Foreign key FK_Users_Accounts_Username already exists';
END

-- 5) Ensure Roles.RoleName has unique constraint (if missing)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Roles') AND is_unique = 1 AND name LIKE 'UX_Roles_RoleName%')
BEGIN
    -- try to create a unique index; if one already exists with different name skip
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Roles') AND is_unique = 1 AND COL_NAME(object_id, key_ordinal) = 'RoleName')
    BEGIN
        PRINT 'Creating unique index UX_Roles_RoleName on Roles(RoleName)';
        CREATE UNIQUE INDEX UX_Roles_RoleName ON dbo.Roles(RoleName);
    END
END

COMMIT TRANSACTION;
PRINT 'Schema alignment completed successfully.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    DECLARE @errMsg nvarchar(4000) = ERROR_MESSAGE();
    PRINT 'Schema alignment failed: ' + @errMsg;
    THROW;
END CATCH;
GO

PRINT 'Script finished.';
