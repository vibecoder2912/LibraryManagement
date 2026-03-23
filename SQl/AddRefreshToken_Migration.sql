-- SQL Migration Script: Add RefreshToken Table for JWT Token Refresh Mechanism
-- Created: 2026-03-23
-- Purpose: Enable JWT token refresh without requiring user re-login

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.RefreshTokens') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[RefreshTokens] (
        [RefreshTokenID] INT PRIMARY KEY IDENTITY(1,1),
        [AccountID] INT NOT NULL,
        [Token] NVARCHAR(MAX) NOT NULL UNIQUE,
        [ExpiryDate] DATETIME2 NOT NULL,
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [RevokedDate] DATETIME2 NULL,
        CONSTRAINT FK_RefreshTokens_Accounts FOREIGN KEY ([AccountID]) 
            REFERENCES [dbo].[Accounts] ([AccountID]) 
            ON DELETE CASCADE
    );

    -- Create index on Token for faster lookups
    CREATE NONCLUSTERED INDEX IX_RefreshToken_Token ON [dbo].[RefreshTokens] ([Token]);

    -- Create index on AccountID for user-specific queries
    CREATE NONCLUSTERED INDEX IX_RefreshToken_AccountID ON [dbo].[RefreshTokens] ([AccountID]);

    -- Create index for cleanup queries
    CREATE NONCLUSTERED INDEX IX_RefreshToken_ExpiryDate ON [dbo].[RefreshTokens] ([ExpiryDate]);

    PRINT 'RefreshTokens table created successfully.';
END
ELSE
BEGIN
    PRINT 'RefreshTokens table already exists.';
END;

-- Stored Procedure to clean up expired refresh tokens (optional, for maintenance)
IF EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.sp_CleanupExpiredRefreshTokens') AND type in (N'P'))
    DROP PROCEDURE [dbo].[sp_CleanupExpiredRefreshTokens];

CREATE PROCEDURE [dbo].[sp_CleanupExpiredRefreshTokens]
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM [dbo].[RefreshTokens]
    WHERE [ExpiryDate] < GETUTCDATE()
    AND [RevokedDate] IS NULL;
    
    PRINT 'Expired refresh tokens cleaned up.';
END;
