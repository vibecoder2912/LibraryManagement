# Azure SQL Authentication Fix

## Problem
The API was configured to use "Active Directory Default" (Managed Identity) authentication, which only works in Azure App Service when properly configured. Since it wasn't set up correctly, the API couldn't connect to the database (500 errors).

## Solution: Switch to SQL Username/Password Authentication

### Step 1: Create SQL Login (Run in Azure SQL Database)
Use Azure Data Studio or SSMS to connect, then execute:

```sql
-- Create login
CREATE LOGIN appuser WITH PASSWORD = 'REMOVED';

-- Create user in database
CREATE USER appuser FOR LOGIN appuser;

-- Grant permissions
ALTER ROLE db_datareader ADD MEMBER appuser;
ALTER ROLE db_datawriter ADD MEMBER appuser;
```

### Step 2: Update Azure App Service Connection String
In Azure Portal:
1. Go to: **App Service** → **Configuration** → **Connection strings**
2. Add/Update `DefaultConnection`:
   - **Name:** `DefaultConnection`
   - **Value:** `Server=tcp:library-mgmt-sql.database.windows.net,1433;Initial Catalog=free-sql-db-0928977;User ID=appuser;Password=REMOVED;Persist Security Info=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;`
3. **Save** and **Restart** the App Service

### Step 3: Verify Connection
Test with:
```powershell
curl https://library-mgmt-egc9fjebaydtfkby.southeastasia-01.azurewebsites.net/api/books
```

Expected response (success):
```json
{"success":true,"message":"Lấy danh sách sách thành công","data":[]}
```

## Notes
- The API's `appsettings.json` files have been updated to use SQL auth
- Connection string in Azure App Service Settings **overrides** the local appsettings
- The password `REMOVED` can be changed — just update both SQL and Azure App Service
- For production, use a strong password and store it in Azure Key Vault

## Next Steps for WinForms
Once the API is working, test WinForms login:
- The WinForms app will call: `POST /api/auth/login` on the API
- Should now succeed and return a JWT token
