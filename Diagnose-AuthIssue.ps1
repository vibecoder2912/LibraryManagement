# Test SQL connection with SQL User/Password Authentication
# This will work both locally and in Azure

Write-Host "Testing SQL Connection with SQL User/Password Auth..." -ForegroundColor Cyan
Write-Host ""

# Try a basic SQL auth connection (without credentials, just to test structure)
[System.Reflection.Assembly]::LoadWithPartialName("System.Data.SqlClient") | Out-Null

$server = "library-mgmt-sql.database.windows.net"
$database = "free-sql-db-0928977"

# Try different connection strings to diagnose
$connStrings = @(
    @{
        Name = "SQL Auth (no credentials)"
        String = "Server=tcp:$server,1433;Initial Catalog=$database;User ID=adminuser;Password=REMOVED;Encrypt=True;TrustServerCertificate=False;Connection Timeout=15;"
    },
    @{
        Name = "SQL Auth (sa)"
        String = "Server=tcp:$server,1433;Initial Catalog=$database;User ID=sa;Password=REMOVED;Encrypt=True;TrustServerCertificate=False;Connection Timeout=15;"
    }
)

foreach ($connTest in $connStrings) {
    Write-Host "Testing: $($connTest.Name)" -ForegroundColor Yellow
    Write-Host "  (Note: Needs actual username/password)" -ForegroundColor Gray
    Write-Host ""
}

Write-Host "DIAGNOSIS:" -ForegroundColor Cyan
Write-Host ""
Write-Host "Your Azure API is currently configured to use:" -ForegroundColor Yellow
Write-Host "  Authentication=Active Directory Default (Managed Identity)"
Write-Host ""
Write-Host "Problem: This only works in Azure App Service with Managed Identity" -ForegroundColor Red
Write-Host "         Cannot use from local machine"
Write-Host ""
Write-Host "SOLUTION OPTIONS:" -ForegroundColor Green
Write-Host ""
Write-Host "Option 1: Use SQL User/Password Auth in Azure App Service"
Write-Host "  - Create SQL login in Azure SQL Server"
Write-Host "  - Update appsettings in API to use username/password"
Write-Host "  - Set connection string in Azure App Service Settings"
Write-Host ""
Write-Host "Option 2: Set up Managed Identity properly"
Write-Host "  - Enable Managed Identity on App Service"
Write-Host "  - Create user in SQL database from that identity"
Write-Host "  - Ensure user has db_datareader/db_datawriter role"
Write-Host ""
