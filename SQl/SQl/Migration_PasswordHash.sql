-- =============================================
-- MIGRATION: Hash existing plain-text passwords with BCrypt
-- 
-- IMPORTANT: This script must be run from a C# utility since 
-- SQL Server doesn't natively support BCrypt. 
-- Run the HashExistingPasswords utility after deploying the new code.
--
-- This script just increases the Password column size to accommodate
-- BCrypt hashes (60 characters).
-- =============================================
USE LibraryManagement;
GO

-- Increase Password column length to accommodate BCrypt hash (60 chars)
IF COL_LENGTH('Accounts', 'Password') < 255
BEGIN
    ALTER TABLE Accounts ALTER COLUMN Password NVARCHAR(255) NOT NULL;
    PRINT N'✓ Password column resized to NVARCHAR(255)';
END
ELSE
    PRINT N'Password column already NVARCHAR(255)';
GO
