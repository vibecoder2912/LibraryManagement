-- SQL Server Login Setup Script (Alternative to Azure AD)
-- Creates SQL login and database user with necessary permissions
-- Use this if Azure AD is not available or preferred

-- IMPORTANT: Replace these values with your actual credentials
DECLARE @LoginName NVARCHAR(128) = N'library_api_user';
DECLARE @Password NVARCHAR(128) = N'YourSecurePassword123!@#'; -- Change this!
DECLARE @DatabaseName NVARCHAR(128) = N'LibraryMngt';

-- Part 1: Create Login (Server level)
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = @LoginName)
BEGIN
    PRINT N'Creating SQL Server login: ' + @LoginName;
    DECLARE @CreateLoginSQL NVARCHAR(MAX) = N'CREATE LOGIN [' + @LoginName + N'] WITH PASSWORD = ''' + @Password + N''';';
    EXEC sp_executesql @CreateLoginSQL;
    PRINT N'✓ Login created successfully';
END
ELSE
BEGIN
    PRINT N'Login already exists: ' + @LoginName;
END

-- Part 2: Create Database User (Database level)
DECLARE @CreateUserSQL NVARCHAR(MAX);
SET @CreateUserSQL = N'
USE [' + @DatabaseName + N'];
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = ''' + @LoginName + N''')
BEGIN
    PRINT N''Creating database user: ' + @LoginName + N''';
    CREATE USER [' + @LoginName + N'] FOR LOGIN [' + @LoginName + N'];
    PRINT N''✓ Database user created'';
END
ELSE
BEGIN
    PRINT N''Database user already exists: ' + @LoginName + N''';
END

-- Grant permissions on Vietnamese tables
PRINT N''Granting table permissions...'';

GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[Tài khoản] TO [' + @LoginName + N'];
GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[Vai Trò] TO [' + @LoginName + N'];
GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[Người dùng] TO [' + @LoginName + N'];
GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[Sách] TO [' + @LoginName + N'];
GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[Yêu cầu] TO [' + @LoginName + N'];

-- Grant EXECUTE on stored procedures
PRINT N''Granting stored procedure permissions...'';
DECLARE @ProcName NVARCHAR(256);
DECLARE proc_cursor CURSOR FOR
    SELECT name FROM sys.objects WHERE type = ''P'' AND name LIKE ''sp_%'';

OPEN proc_cursor;
FETCH NEXT FROM proc_cursor INTO @ProcName;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @GrantSQL NVARCHAR(MAX) = N''GRANT EXECUTE ON [dbo].['' + @ProcName + N''] TO [' + @LoginName + N']'';
    EXEC sp_executesql @GrantSQL;
    FETCH NEXT FROM proc_cursor INTO @ProcName;
END

CLOSE proc_cursor;
DEALLOCATE proc_cursor;

PRINT N''✓ All permissions granted successfully!'';

-- Verify permissions
PRINT N'''';
PRINT N''Verifying permissions for: ' + @LoginName + N''';
SELECT 
    ''' + @LoginName + N''' AS [User],
    OBJECT_NAME(permission.major_id) AS [Object Name],
    permission.permission_name AS [Permission]
FROM sys.database_permissions permission
INNER JOIN sys.database_principals principals ON permission.grantee_principal_id = principals.principal_id
WHERE principals.name = ''' + @LoginName + N'''
ORDER BY [Object Name];
';

EXEC sp_executesql @CreateUserSQL;

PRINT N'';
PRINT N'Setup completed!';
PRINT N'';
PRINT N'Update your connection string to:';
PRINT N'Server=tcp:library-mgmt-sql.database.windows.net,1433;Initial Catalog=LibraryMngt;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;User Id=' + @LoginName + N';Password=<your-password>;';
