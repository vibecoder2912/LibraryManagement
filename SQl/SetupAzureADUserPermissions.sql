-- Azure SQL Database Setup Script
-- Creates Azure AD user for the application and grants necessary permissions
-- Run this as server admin (AD admin) on the target database

-- Replace with your Azure AD service principal or managed identity name
-- Format: [aad-object-email] or [aad-object-id@tenant-id]
DECLARE @AzureADUser NVARCHAR(128) = N'library-mgmt'; -- Adjust based on your app registration name

-- Check if Azure AD user already exists
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = @AzureADUser AND type = 'E')
BEGIN
    -- Create Azure AD user (replace with your actual Azure AD object)
    DECLARE @CreateUserSQL NVARCHAR(MAX) = N'CREATE USER [' + @AzureADUser + N'] FROM EXTERNAL PROVIDER;';
    PRINT N'Creating Azure AD user: ' + @AzureADUser;
    EXEC sp_executesql @CreateUserSQL;
END
ELSE
BEGIN
    PRINT N'Azure AD user already exists: ' + @AzureADUser;
END

-- Grant permissions on tables
PRINT N'Granting permissions...';

-- Grant permissions on all new Vietnamese-named tables
GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[Tài khoản] TO [library-mgmt];
GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[Vai Trò] TO [library-mgmt];
GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[Người dùng] TO [library-mgmt];
GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[Sách] TO [library-mgmt];
GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[Yêu cầu] TO [library-mgmt];

-- Grant permissions on stored procedures
PRINT N'Granting EXECUTE permissions on stored procedures...';

-- Get all stored procedures and grant EXECUTE
DECLARE @ProcName NVARCHAR(256);
DECLARE proc_cursor CURSOR FOR
    SELECT name FROM sys.objects WHERE type = 'P' AND name LIKE 'sp_%';

OPEN proc_cursor;
FETCH NEXT FROM proc_cursor INTO @ProcName;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @GrantSQL NVARCHAR(MAX) = N'GRANT EXECUTE ON [dbo].[' + @ProcName + N'] TO [library-mgmt];';
    EXEC sp_executesql @GrantSQL;
    FETCH NEXT FROM proc_cursor INTO @ProcName;
END

CLOSE proc_cursor;
DEALLOCATE proc_cursor;

PRINT N'✓ Azure AD user permissions setup completed successfully!';

-- Verify permissions
PRINT N'';
PRINT N'Verifying permissions:';
SELECT 
    @AzureADUser AS [User],
    OBJECT_NAME(permission.major_id) AS [Object Name],
    permission.permission_name AS [Permission]
FROM sys.database_permissions permission
INNER JOIN sys.database_principals principals ON permission.grantee_principal_id = principals.principal_id
WHERE principals.name = @AzureADUser
ORDER BY [Object Name];
