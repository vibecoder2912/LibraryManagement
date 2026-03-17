# Azure Deployment - Your Configuration

## Your Azure Resources
- **App Service:** library-mgmt
- **SQL Server:** library-mgmt-sql
- **SQL Database:** free-sql-db-0928977
- **Connection String:** `Server=tcp:library-mgmt-sql.database.windows.net,1433;Initial Catalog=free-sql-db-0928977;Persist Security Info=False;User ID=CloudSAc910c0c1;Password=REMOVED;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;`

---

## Step 1: Update Your Connection String
Replace `REMOVED` in the connection string above with your actual SQL Server admin password, then save it.

Example:
```
Server=tcp:library-mgmt-sql.database.windows.net,1433;Initial Catalog=free-sql-db-0928977;Persist Security Info=False;User ID=CloudSAc910c0c1;Password=REMOVED;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

---

## Step 2: Generate JWT Secret
Run this in PowerShell:
```powershell
# Generate secure JWT key
node -e "console.log(require('crypto').randomBytes(32).toString('base64'))"
```
Copy the output (long base64 string) - you'll need this next.

---

## Step 3: Configure App Service in Azure Portal

1. Go to Azure Portal
2. Find your App Service: **library-mgmt**
3. Click **Configuration** > **Application settings**
4. Add these 3 new settings:

| Key | Value |
|-----|-------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | *Your full connection string from Step 1* |
| `Jwt__SecretKey` | *Your JWT key from Step 2* |

5. Click **Save**

---

## Step 4: Deploy API to Azure

Use **Method 1: Visual Studio Publish** (Easiest)

1. Go to VS **Solution Explorer**
2. Right-click `LibraryManagement.API` project
3. Select **Publish**
4. Choose **Azure** as target
5. Select **Azure App Service** (Windows)
6. Log in and select your app service: `library-mgmt`
7. Click **Finish** and then **Publish**

**Wait** for deployment to complete (check Output window).

---

## Step 5: Run Database Migrations

Open **PowerShell** and run:

```powershell
cd "e:\Windows Apps\LibraryManagement\LibraryManagement.API"

# Set your Azure SQL connection string
$env:ConnectionStrings__DefaultConnection = "Server=tcp:library-mgmt-sql.database.windows.net,1433;Initial Catalog=free-sql-db-0928977;Persist Security Info=False;User ID=CloudSAc910c0c1;Password=REMOVED;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

# Run migrations
dotnet ef database update
```

This will create all database tables in Azure SQL.

---

## Step 6: Test Your Deployment

Open browser and go to:
```
https://library-mgmt.azurewebsites.net/swagger
```

You should see Swagger UI with all API endpoints.

---

## Step 7: Update WinForms Config

Edit `LibraryManagement/appsettings.json`:

```json
{
  "ApiSettings": {
    "BaseUrl": "https://library-mgmt.azurewebsites.net",
    "Timeout": 30
  }
}
```

---

## Troubleshooting

| Issue | Solution |
|-------|----------|
| **Deployment fails** | Check App Service > Deployment Center for error logs |
| **500 errors from API** | Check App Service > Log stream for exceptions |
| **Database connection error** | Verify connection string and firewall rules in SQL Server |
| **Swagger not showing** | Wait 2-3 minutes after publish, or restart App Service |

---

## Progress Checklist

- [ ] Connection string configured in App Service
- [ ] JWT secret configured in App Service
- [ ] API published to App Service
- [ ] Database migrations run successfully
- [ ] Swagger UI accessible at `/swagger` endpoint
- [ ] WinForms appsettings.json updated
- [ ] Ready to test!

