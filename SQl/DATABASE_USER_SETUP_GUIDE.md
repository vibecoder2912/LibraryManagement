# Database User Setup Instructions
# For Azure SQL Database - Library Management System

## Problem
The application is getting "Login failed for user '<token-identified principal>'" when trying to connect to the database. This means the Azure AD principal doesn't have a corresponding database user with proper permissions.

## Solution Overview
Two approaches based on your authentication method:

### Option 1: Azure AD Authentication (Recommended for App Service)
**Use if:** Your App Service uses Managed Identity or Service Principal

**Steps:**
1. Run `SetupAzureADUserPermissions.sql` as Server Admin or AD Admin
2. Update the script with your Azure AD principal name:
   - For App Service Managed Identity: Use App Service name
   - For Service Principal: Use `app-id@tenant-id` or principal name
3. Connect to Azure SQL with AD credentials and execute

**Connection String (already correct in appsettings.json):**
```
Authentication="Active Directory Default"
```

### Option 2: SQL Authentication (If Azure AD not available)
**Use if:** You can't use Azure AD or prefer SQL login

**Steps:**
1. Run `SetupSQLLoginUserPermissions.sql` as Server Admin
2. Update these values in the script:
   - `@LoginName = 'library_api_user'` (SQL login name)
   - `@Password = <your-strong-password> (Strong password)
3. Update `appsettings.Production.json` connection string:
```json
"DefaultConnection": "Server=tcp:library-mgmt-sql.database.windows.net,1433;Initial Catalog=LibraryMngt;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;User Id=library_api_user;Password=<your-password>;"
```

## What These Scripts Do
✓ Create database user (from Azure AD or SQL login)
✓ Grant SELECT, INSERT, UPDATE, DELETE on all tables:
  - [Tài khoản] (Accounts)
  - [Vai Trò] (Roles)
  - [Người dùng] (Users)
  - [Sách] (Books)
  - [Yêu cầu] (Requests)
✓ Grant EXECUTE on all stored procedures
✓ Verify permissions were set correctly

## Troubleshooting
If you still get login errors after running the scripts:

1. **Verify user was created:**
```sql
SELECT name, type_desc FROM sys.database_principals 
WHERE name = 'your_user_name';
```

2. **Check permissions:**
```sql
SELECT * FROM sys.database_permissions dp
INNER JOIN sys.database_principals dp2 ON dp.grantee_principal_id = dp2.principal_id
WHERE dp2.name = 'your_user_name';
```

3. **Test connection** from your local machine with SQL Server Management Studio using the same credentials before deploying

## Security Notes
- Store SQL passwords in Azure Key Vault or App Service Configuration
- Use Managed Identity (Option 1) when possible - no passwords to manage
- For production, use STRONG passwords (20+ chars, mixed case, numbers, symbols)
- Regularly rotate credentials and audit access logs
