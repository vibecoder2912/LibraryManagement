# Azure Deployment Guide - LibraryManagement API

## Your Azure Configuration

- **App Service:** library-mgmt-egc9fjebaydtfkby
- **Region:** Southeast Asia
- **URL:** https://library-mgmt-egc9fjebaydtfkby.southeastasia-01.azurewebsites.net
- **SQL Server:** library-mgmt-sql.database.windows.net
- **SQL Database:** free-sql-db-0928977
- **SQL Username:** CloudSAc910c0c1
- **JWT Secret:** REMOVED

---

## Deployment Steps

### Step 1: Verify App Service Settings in Azure Portal

1. Go to [Azure Portal](https://portal.azure.com)
2. Find App Service: **library-mgmt-egc9fjebaydtfkby**
3. Click **Configuration** → **Application settings**
4. **Add/Update these settings:**

| Key | Value |
|-----|-------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | `Server=tcp:library-mgmt-sql.database.windows.net,1433;Initial Catalog=free-sql-db-0928977;Persist Security Info=False;User ID=CloudSAc910c0c1;Password=REMOVED;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;` |
| `Jwt__SecretKey` | `REMOVED` |

**Make sure to replace `REMOVED` with your actual Azure SQL admin password.**

5. Click **Save** and wait for restart

---

### Step 2: Publish API to Azure (Method 1 - Visual Studio)

1. Go to Visual Studio
2. Right-click **LibraryManagement.API** project
3. Select **Publish**
4. Choose **Azure** as target
5. Select **Azure App Service (Windows)**
6. **Select your App Service:**
   - Look for: `library-mgmt-egc9fjebaydtfkby`
   - Region: Southeast Asia
7. Click **Finish**
8. Click the green **Publish** button
9. **Wait for deployment to complete** (watch Output window)

---

### Step 3: Deploy Using Azure CLI (Method 2 - Alternative)

```powershell
# Set your resource group and app service name
$resourceGroup = "library-mgmt-rg"
$appService = "library-mgmt-egc9fjebaydtfkby"

# Navigate to API project
cd "e:\Windows Apps\LibraryManagement\LibraryManagement.API"

# Build Release
dotnet build -c Release

# Publish to folder
dotnet publish -c Release -o ./publish

# Deploy using zip
cd publish
Compress-Archive -Path * -DestinationPath ../deploy.zip -Force
cd ..

# Upload to Azure
az webapp deployment source config-zip `
  --resource-group $resourceGroup `
  --name $appService `
  --src deploy.zip
```

---

### Step 4: Run Database Migrations on Azure

After deployment completes:

```powershell
cd "e:\Windows Apps\LibraryManagement\LibraryManagement.API"

# Replace with YOUR actual SQL password
$connectionString = "Server=tcp:library-mgmt-sql.database.windows.net,1433;Initial Catalog=free-sql-db-0928977;Persist Security Info=False;User ID=CloudSAc910c0c1;Password=REMOVED;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

# Set environment variable
$env:ConnectionStrings__DefaultConnection = $connectionString

# Run migrations
dotnet ef database update
```

---

### Step 5: Verify Deployment

Open browser and visit:
```
https://library-mgmt-egc9fjebaydtfkby.southeastasia-01.azurewebsites.net/swagger
```

You should see:
- ✅ Swagger UI loads
- ✅ API endpoints visible
- ✅ No 400 "Invalid Hostname" error

---

### Step 6: Test API Endpoints

In Swagger UI, test the login endpoint:

**POST** `/api/auth/login`
```json
{
  "username": "your-username",
  "password": "REMOVED"
}
```

Expected response:
```json
{
  "success": true,
  "message": "Login successful",
  "token": "eyJhbGc...",
  "user": {
    "userID": 1,
    "username": "your-username",
    "fullName": "Your Name",
    "roleName": "Student"
  }
}
```

---

### Step 7: Update & Test WinForms

Your WinForms is already configured to use:
```
https://library-mgmt-egc9fjebaydtfkby.southeastasia-01.azurewebsites.net
```

To test:
```powershell
cd "e:\Windows Apps\LibraryManagement\LibraryManagement"
dotnet run
```

Login with your credentials → should connect to cloud API.

---

## Troubleshooting

| Issue | Solution |
|-------|----------|
| **400 Bad Request - Invalid Hostname** | Restart App Service, clear browser cache, use incognito mode |
| **SQL Connection Error** | Verify password in connection string, check SQL Server firewall rules |
| **Swagger not loading** | Wait 2-3 minutes after publish, check Application logs |
| **"Cannot connect to API"** (WinForms) | Verify URL in appsettings.json, check AllowedHosts in Production config |
| **404 Not Found** | Check if API published correctly, restart App Service |

---

## Deployment Checklist

- [ ] Azure Portal settings configured (ASPNETCORE_ENVIRONMENT, ConnectionStrings, JWT)
- [ ] API published to App Service
- [ ] Database migrations run successfully
- [ ] Swagger UI accessible
- [ ] Login endpoint tested and returns JWT token
- [ ] WinForms connects and displays books
- [ ] Users can login and use the app

---

## Next Steps After Deployment

1. **Monitor Performance**
   - App Service → Metrics → Monitor CPU and memory
   - Enable Application Insights for detailed analytics

2. **Set Up Backups**
   - SQL Database → Backups → Configure retention policy

3. **Configure Auto-Scale** (Optional)
   - App Service → Scale out → Set CPU threshold rules

4. **Set Up Custom Domain** (Optional)
   - App Service → Custom domains → Add your domain

---

**Ready to deploy? Follow Step 1 (Azure Portal config) then Step 2 (VS Publish)!**
