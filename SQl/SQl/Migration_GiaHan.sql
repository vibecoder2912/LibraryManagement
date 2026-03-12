-- =============================================
-- MIGRATION: Add GiaHan to RequestType CHECK constraint
-- Run this on an existing LibraryManagement database
-- =============================================
USE LibraryManagement;
GO

-- Find and drop the existing CHECK constraint on RequestType
DECLARE @ConstraintName NVARCHAR(200);
SELECT @ConstraintName = cc.name
FROM sys.check_constraints cc
JOIN sys.columns c ON cc.parent_object_id = c.object_id AND cc.parent_column_id = c.column_id
WHERE cc.parent_object_id = OBJECT_ID('Requests') AND c.name = 'RequestType';

IF @ConstraintName IS NOT NULL
BEGIN
    EXEC('ALTER TABLE Requests DROP CONSTRAINT ' + @ConstraintName);
    PRINT N'Dropped old CHECK constraint: ' + @ConstraintName;
END
GO

-- Add new CHECK constraint including GiaHan
ALTER TABLE Requests ADD CONSTRAINT CHK_Requests_RequestType 
    CHECK (RequestType IN (N'Muon', N'Tra', N'ThemSachMoi', N'TaiBan', N'GiaHan'));
GO

PRINT N'✓ Added GiaHan to RequestType CHECK constraint';
GO
