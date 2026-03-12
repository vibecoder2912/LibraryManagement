-- =============================================
-- Migration: Add Admin role to the system
-- Run this ONCE on an existing database.
-- =============================================

USE LibraryManagement;
GO

-- 1. Add 'Admin' role to Roles table (if not exists)
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = N'Admin')
BEGIN
    INSERT INTO Roles (RoleName) VALUES (N'Admin');
    PRINT N'✓ Added Admin role to Roles table.';
END
ELSE
    PRINT N'⚠ Admin role already exists in Roles table.';
GO

-- 2. Update UserType CHECK constraint to allow 'Admin'
-- Find and drop the old constraint
DECLARE @constraintName NVARCHAR(200);
SELECT @constraintName = cc.name
FROM sys.check_constraints cc
INNER JOIN sys.columns c ON cc.parent_object_id = c.object_id
    AND cc.parent_column_id = c.column_id
WHERE cc.parent_object_id = OBJECT_ID('Users')
  AND c.name = 'UserType';

IF @constraintName IS NOT NULL
BEGIN
    EXEC('ALTER TABLE Users DROP CONSTRAINT ' + @constraintName);
    PRINT N'✓ Dropped old UserType CHECK constraint: ' + @constraintName;
END
ELSE
    PRINT N'⚠ No existing UserType CHECK constraint found.';

-- Add new constraint including 'Admin'
ALTER TABLE Users
ADD CONSTRAINT CHK_Users_UserType CHECK (UserType IN (N'Student', N'Lecturer', N'Librarian', N'Admin'));
PRINT N'✓ Added new UserType CHECK constraint (Student, Lecturer, Librarian, Admin).';
GO

-- 3. Create a default admin account (password: admin123, BCrypt hashed)
-- The hash below is for 'admin123'. Change the password after first login!
DECLARE @AdminRoleID INT;
SELECT @AdminRoleID = RoleID FROM Roles WHERE RoleName = N'Admin';

IF NOT EXISTS (SELECT 1 FROM Accounts WHERE Username = N'admin')
BEGIN
    -- Insert the account
    INSERT INTO Accounts (Username, Password, RoleID, Status)
    VALUES (N'admin', N'$2a$11$K5k.DqJAGJF0eUWBxPmRauIZFGxqHq/UpQr0WH5LH7y6G5fFVxmYi', @AdminRoleID, N'Active');
    
    -- Insert the user record
    INSERT INTO Users (FullName, Email, Username, UserType)
    VALUES (N'Quản trị viên', N'admin@library.local', N'admin', N'Admin');
    
    PRINT N'✓ Created default admin account (username: admin, password: admin123).';
    PRINT N'  ⚠ IMPORTANT: Change the admin password after first login!';
END
ELSE
    PRINT N'⚠ Account "admin" already exists.';
GO

PRINT N'';
PRINT N'=== Admin Migration Complete ===';
GO
