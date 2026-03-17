# Azure Deployment Guide - Library Management API

## Prerequisites
- Azure account with subscription
- Azure CLI installed (`az` command)
- .NET 10 SDK installed locally
- Visual Studio or VS Code

## Step 1: Create Azure Resources

### Option A: Using Azure Portal (Manual)

1. **Create Resource Group**
   ```
   Resource Group > Create
   - Name: library-mgmt-rg
   - Region: East Asia (or your preferred region)
   ```

2. **Create Azure SQL Database**
   ```
   SQL Database > Create
   - Resource: library-mgmt-rg
   - Database name: LibraryManagement
   - Server: Create new
     - Server name: library-mgmt-sql-{uniqueid}
     - Admin username: dbadmin
     - Password: {StrongPassword123!}
     - Region: East Asia
   - Pricing tier: Basic (for development/testing)
   ```

3. **Create App Service**
   ```
   App Service > Create
   - Name: library-mgmt-api-{uniqueid}
   - Resource: library-mgmt-rg
   - Runtime: .NET 10
   - OS: Windows
   - Region: East Asia
   - App Service Plan: Create new (B1 Basictier for testing)
   ```

### Option B: Using Azure CLI

```bash
# Set variables
RESOURCE_GROUP="library-mgmt-rg"
SQL_SERVER="library-mgmt-sql-$(date +%s)"
DB_NAME="LibraryManagement"
APP_SERVICE="library-mgmt-api-$(date +%s)"
REGION="eastasia"
DB_PASSWORD="YourStrongPassword123!"

# Create resource group
az group create --name $RESOURCE_GROUP --location $REGION

# Create SQL Server
az sql server create \
  --name $SQL_SERVER \
  --resource-group $RESOURCE_GROUP \
  --location $REGION \
  --admin-user dbadmin \
  --admin-password $DB_PASSWORD

# Create database
az sql db create \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER \
  --name $DB_NAME \
  --edition Basic

# Create App Service Plan
az appservice plan create \
  --name library-mgmt-plan \
  --resource-group $RESOURCE_GROUP \
  --sku B1 \
  --is-linux

# Create App Service (Windows)
az webapp create \
  --resource-group $RESOURCE_GROUP \
  --plan library-mgmt-plan \
  --name $APP_SERVICE \
  --runtime "DOTNET|10.0"

# Allow local IP to SQL Server (adjust IP as needed)
az sql server firewall-rule create \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER \
  --name AllowLocalIP \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 255.255.255.255
```

## Step 2: Configure Connection String and Secrets

1. **Get SQL Server Connection String**
   - Azure Portal > SQL Database > Connection strings
   - Copy the ADO.NET connection string

2. **Create Configuration in App Service**
   ```
   App Service > Configuration > Application settings
   - Add new:
     - Key: ASPNETCORE_ENVIRONMENT
     - Value: Production
   
   - Add new:
     - Key: ConnectionStrings__DefaultConnection
     - Value: {your-connection-string-from-step-1}
   
   - Add new:
     - Key: Jwt__SecretKey
     - Value: {generate-secure-key}
   ```

3. **Generate Secure JWT Secret**
   ```bash
   # Generate 256-bit key (base64)
   node -e "console.log(require('crypto').randomBytes(32).toString('base64'))"
   ```

## Step 3: Publish API to Azure

### Method 1: Visual Studio Publish

1. Right-click `LibraryManagement.API` project
2. Select "Publish"
3. Choose "Azure" as target
4. Select "Azure App Service (Windows)"
5. Select the App Service created above
6. Configure settings:
   - Leave database connection as is (will use App Service config)
   - Enable all features
7. Click "Publish"

### Method 2: Azure CLI Deploy

```bash
# Build locally
cd LibraryManagement.API
dotnet build -c Release

# Publish to App Service
dotnet publish -c Release -o ./publish

# Deploy using zip
cd publish
zip -r ../deploy.zip *
az webapp deployment source config-zip \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --src ../deploy.zip
```

### Method 3: GitHub Actions (Continuous Deployment)

1. Add workflow file `.github/workflows/deploy.yml`:

```yaml
name: Deploy to Azure

on:
  push:
    branches: [ main ]
    paths:
      - 'LibraryManagement.API/**'

env:
  AZURE_RESOURCEGROUP: 'library-mgmt-rg'
  AZURE_APPSERVICE: 'library-mgmt-api-{uniqueid}'

jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '10.x'
      
      - name: Build
        run: |
          cd LibraryManagement.API
          dotnet build -c Release
      
      - name: Publish
        run: |
          cd LibraryManagement.API
          dotnet publish -c Release -o ./published
      
      - name: Deploy
        uses: azure/webapps-deploy@v2
        with:
          app-name: ${{ env.AZURE_APPSERVICE }}
          publish-profile: ${{ secrets.AZURE_PUBLISH_PROFILE }}
          package: LibraryManagement.API/published
```

## Step 4: Initialize Database

After deployment, run migrations on Azure:

```bash
# Connect to Azure VM (if needed) or use local publish
cd LibraryManagement.API

# Set Azure connection string
$env:ConnectionStrings__DefaultConnection = "{your-azure-connection-string}"

# Apply migrations
dotnet ef database update
```

## Step 5: Verify Deployment

1. Navigate to `https://{your-api-domain}.azurewebsites.net/swagger`
2. Should see Swagger UI for API endpoints
3. Test `/api/auth/login` endpoint

## Step 6: Update WinForms Configuration

In `LibraryManagement/appsettings.json`:

```json
{
  "ApiSettings": {
    "BaseUrl": "https://{your-api-domain}.azurewebsites.net",
    "Timeout": 30
  }
}
```

## Troubleshooting

### Connection String Issues
- Check SQL Server firewall rules in Azure Portal
- Verify username/password from App Service Configuration

### Deployment Fails
- Check App Service deployment logs: Azure Portal > App Service > Deployment Center
- View live logs: `az webapp log tail --resource-group $RESOURCE_GROUP --name $APP_SERVICE`

### API Returns 500 Errors
- Check Application Insights if enabled
- Review logs: `az webapp log download --resource-group $RESOURCE_GROUP --name $APP_SERVICE`

### HTTPS Certificate Issues
- Azure App Service provides free SSL certificate
- Enforce HTTPS: Azure Portal > App Service > TLS/SSL settings

## Monitoring & Scaling

1. **Enable Application Insights**
   - App Service > Application Insights > Enable
   - Monitor API performance and errors

2. **Scale Up/Down**
   - App Service > Scale up (App Service plan)
   - Upgrade to Standard or Premium for production

3. **Set Auto-scale**
   - App Service > Scale out
   - Create auto-scale rules based on CPU/Memory

## Cost Estimation (Monthly)

- Azure SQL Database (Basic): ~$5-15
- App Service (B1): ~$10-15
- Application Insights: ~$0-5
- **Total**: ~$15-35/month

---

## Next Steps

After successful Azure deployment:
1. Test API endpoints with actual cloud database
2. Configure custom domain (if needed)
3. Set up CI/CD pipeline (GitHub Actions)
4. Enable monitoring and alerting
5. Plan for backup and disaster recovery
