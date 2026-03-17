# Azure Deployment Configuration

## Your Generated JWT Secret
```
REMOVED
```

**Action Required in Azure Portal:**
1. Go to [Azure Portal](https://portal.azure.com)
2. Find App Service: `library-mgmt`
3. Click **Configuration** > **Application settings**
4. Add these settings if not already added:

| Key | Value |
|-----|-------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | `Server=tcp:library-mgmt-sql.database.windows.net,1433;Initial Catalog=free-sql-db-0928977;Persist Security Info=False;User ID=CloudSAc910c0c1;Password=REMOVED;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;` |
| `Jwt__SecretKey` | `REMOVED` |

5. Click **Save**

---

**After you add the settings in Azure Portal:**
Run the commands below in PowerShell to rebuild and migrate.
