# Database Migration Guide - Password Hash Fix

## Problem
The database schema uses `PasswordHash` column but the C# model was using `Password` property, causing:
- Null password fields in the database
- BCrypt verification failures
- Login always returns 401 Unauthorized

## Solution
This migration updates the database schema and migrates existing passwords to BCrypt hashed format.

---

## Option 1: EF Core Code-First Migration (RECOMMENDED)

### Step 1: Create Migration
```powershell
cd LibraryManagement.API
dotnet ef migrations add FixPasswordHashSchema
dotnet ef database update
```

This will:
✅ Rename `Password` column to `PasswordHash` if needed
✅ Add `AccountID` primary key
✅ Update foreign keys
✅ Add `CreatedDate` tracking

### Step 2: Hash Existing Plain-Text Passwords
After migration, run the password hashing tool:

```csharp
// In your startup code or admin panel
HashExistingPasswords.Run();
```

This will:
✅ Scan all existing passwords
✅ Check if already hashed (starts with $2a$, $2b$, $2y$)
✅ Hash any plain-text passwords with BCrypt
✅ Report how many were hashed vs already hashed

---

## Option 2: Manual SQL Migration (For Azure SQL Database)

If you prefer manual SQL updates:

### Step 1: Backup Database
```sql
-- Create backup table
SELECT * INTO Accounts_Backup FROM Accounts;
```

### Step 2: Update Schema
```sql
-- Add new columns if needed
IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'AccountID' AND object_id = OBJECT_ID('Accounts'))
BEGIN
    ALTER TABLE Accounts
    ADD AccountID INT IDENTITY(1,1);
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'PasswordHash' AND object_id = OBJECT_ID('Accounts'))
BEGIN
    ALTER TABLE Accounts
    ADD PasswordHash NVARCHAR(MAX);
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'CreatedDate' AND object_id = OBJECT_ID('Accounts'))
BEGIN
    ALTER TABLE Accounts
    ADD CreatedDate DATETIME DEFAULT GETUTCDATE();
END

-- Copy existing passwords if not already hashed
UPDATE Accounts 
SET PasswordHash = Password 
WHERE PasswordHash IS NULL AND Password IS NOT NULL;

-- Drop old Password column if no longer needed
-- ALTER TABLE Accounts DROP COLUMN Password;
```

### Step 3: Update Passwords to BCrypt Format
Use the HashExistingPasswords utility:

```csharp
// Call from Startup.cs or a utility script
using LibraryManagement.Tools;

HashExistingPasswords.Run();
```

---

## Option 3: Azure SQL - Direct T-SQL Script

Execute this script in Azure SQL Query Editor:

```sql
USE [LibraryManagement]
GO

-- Step 1: Add missing columns
ALTER TABLE [Accounts]
ADD 
    PasswordHash NVARCHAR(MAX) NULL,
    CreatedDate DATETIME NULL DEFAULT GETUTCDATE(),
    Status NVARCHAR(20) NULL DEFAULT 'Active'
GO

-- Step 2: Copy existing passwords to PasswordHash (IMPORTANT!)
UPDATE [Accounts]
SET PasswordHash = [Password]
WHERE PasswordHash IS NULL
GO

-- Step 3: Check results
SELECT Username, PasswordHash, Status, CreatedDate 
FROM Accounts 
ORDER BY CreatedDate DESC
GO
```

Then use the HashExistingPasswords tool to hash all plain-text passwords.

---

## Verification Checklist

After migration:

- [ ] Database has `PasswordHash` column (not `Password`)
- [ ] All passwords start with `$2a$`, `$2b$`, or `$2y$` (BCrypt format)
- [ ] Login endpoint returns HTTP 200 for correct credentials
- [ ] Login endpoint returns HTTP 401 for wrong credentials
- [ ] Registration creates hashed passwords
- [ ] Database logs show successful BCrypt verification

---

## Testing the Fix

### 1. Register a New User
```bash
POST /api/auth/register
Content-Type: application/json

{
  "username": "testuser",
  "password": "TestPassword123",
  "fullName": "Test User",
  "email": "test@example.com",
  "phone": "123456789",
  "roleName": "Student"
}
```

Expected response:
```json
{
  "success": true,
  "message": "Đăng ký thành công"
}
```

### 2. Verify Password is Hashed
```sql
SELECT Username, PasswordHash, LEN(PasswordHash) as HashLength
FROM Accounts
WHERE Username = 'testuser'
```

Expected: Hash starts with `$2a$` or `$2b$` and is ~60 characters long

### 3. Login with Correct Credentials
```bash
POST /api/auth/login
Content-Type: application/json

{
  "username": "testuser",
  "password": "TestPassword123"
}
```

Expected response (HTTP 200):
```json
{
  "success": true,
  "message": "Đăng nhập thành công",
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "userID": 1,
    "username": "testuser",
    "fullName": "Test User",
    "role": "Student"
  }
}
```

### 4. Login with Wrong Password
```bash
POST /api/auth/login
Content-Type: application/json

{
  "username": "testuser",
  "password": "WrongPassword"
}
```

Expected response (HTTP 401):
```json
{
  "success": false,
  "message": "Tên đăng nhập hoặc mật khẩu không đúng."
}
```

---

## Azure Deployment Steps

### 1. Prepare Secrets
```bash
az keyvault secret set --vault-name your-keyvault \
  --name "SQLAZURE-CONNECTIONSTRING" \
  --value "Server=tcp:yourserver.database.windows.net,1433;Initial Catalog=LibraryManagement;Persist Security Info=False;User ID=sqladmin;Password=YourPassword;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

### 2. Configure App Service
In Azure Portal → App Service → Configuration → Application Settings:
- Name: `SQLAZURE_CONNECTIONSTRING`
- Value: (paste connection string from Key Vault)

### 3. Deploy API
```bash
dotnet publish -c Release
# Deploy to Azure App Service
```

### 4. Run EF Migrations
```bash
dotnet ef database update --project LibraryManagement.API
```

### 5. Hash Existing Passwords
Call the HashExistingPasswords utility or use Azure Portal → Shell to run:
```csharp
// Run this from a temporary admin endpoint
HashExistingPasswords.Run();
```

---

## Rollback Plan

If something goes wrong:

```sql
-- Step 1: Restore from backup
DROP TABLE Accounts;
EXEC sp_rename 'Accounts_Backup', 'Accounts';

-- Step 2: Revert code changes
git checkout HEAD~1
dotnet publish -c Release
# Redeploy previous version
```

---

## FAQ

**Q: Will this break existing logins?**
A: No. After hashing, existing passwords will work correctly with BCrypt.Verify().

**Q: What if passwords are already hashed?**
A: The utility checks for BCrypt format ($2a$, $2b$, $2y$) and skips already-hashed passwords.

**Q: Can I run HashExistingPasswords multiple times?**
A: Yes. It's safe to run multiple times - it skips already-hashed passwords.

**Q: What's the HashExistingPasswords tool?**
A: It's in `LibraryManagement\Tools\HashExistingPasswords.cs`. It migrates plain-text passwords to BCrypt format.

---

## Related Files Modified

- `LibraryManagement.API/Models/Account.cs` - Updated property names
- `LibraryManagement.API/Data/LibraryManagementDbContext.cs` - Updated configuration
- `LibraryManagement.API/Data/Repositories/AuthRepository.cs` - Enhanced error handling
- `LibraryManagement.API/Controllers/AuthController.cs` - Added logging
- `LibraryManagement.API/Program.cs` - Environment configuration

