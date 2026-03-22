# Azure SQL Connection Debug Script
# This script tests connectivity to Azure SQL Server and identifies the exact failure

Write-Host "=== Azure SQL Server Connection Diagnostics ===" -ForegroundColor Cyan
Write-Host ""

$server = "library-mgmt-sql.database.windows.net"
$database = "free-sql-db-0928977"
$port = 1433

Write-Host "Target Configuration:" -ForegroundColor Yellow
Write-Host "Server: $server"
Write-Host "Database: $database"
Write-Host "Port: $port"
Write-Host ""

# Test 1: DNS Resolution
Write-Host "TEST 1: DNS Resolution" -ForegroundColor Cyan
Write-Host "Resolving hostname $server..." -ForegroundColor Gray
try {
    $dnsResult = [System.Net.Dns]::GetHostAddresses($server)
    Write-Host "✓ SUCCESS: DNS Resolution worked" -ForegroundColor Green
    foreach ($ip in $dnsResult) {
        Write-Host "  → $server = $ip"
    }
}
catch {
    Write-Host "✗ FAILED: DNS cannot resolve $server" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)"
    Write-Host "  → Check if server name is correct"
    Write-Host "  → Check DNS/network connectivity"
}

Write-Host ""
Write-Host "TEST 2: TCP Connectivity (Port $port)" -ForegroundColor Cyan
Write-Host "Attempting TCP connection to $server`:$port..." -ForegroundColor Gray
try {
    $tcpClient = New-Object System.Net.Sockets.TcpClient
    $tcpClient.Connect($server, $port)
    $tcpClient.Close()
    Write-Host "✓ SUCCESS: TCP connection established" -ForegroundColor Green
    Write-Host "  → Firewall/Network is NOT blocking the connection"
}
catch {
    Write-Host "✗ FAILED: Cannot reach SQL Server on port $port" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)"
    Write-Host "  → LIKELY ISSUE: SQL Server firewall is blocking"
    Write-Host "  → ACTION: In Azure Portal, go to SQL Server, then Firewall settings"
    Write-Host "            Enable 'Allow Azure services and resources to access this server'"
}

Write-Host ""
Write-Host "TEST 3: SQL Connection (Azure AD Authentication)" -ForegroundColor Cyan
Write-Host "Testing SQL connection with Managed Identity..." -ForegroundColor Gray

# Check if SqlServer module is available
$sqlModule = Get-Module -Name SqlServer -ListAvailable
if (-not $sqlModule) {
    Write-Host "⚠ SqlServer PowerShell module not found" -ForegroundColor Yellow
    Write-Host "  → Would need: Install-Module -Name SqlServer"
    Write-Host ""
    Write-Host "Alternatively, testing with System.Data.SqlClient..." -ForegroundColor Gray
}

try {
    # Using System.Data.SqlClient
    [System.Reflection.Assembly]::LoadWithPartialName("System.Data.SqlClient") | Out-Null
    
    $connectionString = "Server=tcp:$server,1433;Initial Catalog=$database;Authentication=Active Directory Default;Persist Security Info=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=15;"
    
    Write-Host "Connection String: $connectionString" -ForegroundColor DarkGray
    
    $conn = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    Write-Host "Opening connection..." -ForegroundColor Gray
    $conn.Open()
    
    Write-Host "✓ SUCCESS: Connected to Azure SQL Server!" -ForegroundColor Green
    Write-Host "  → Database is accessible"
    
    # Try query
    $cmd = New-Object System.Data.SqlClient.SqlCommand("SELECT 'SQL Server Connected' as Status", $conn)
    $version = $cmd.ExecuteScalar()
    Write-Host "  → SQL Server Version: $version"
    
    $conn.Close()
}
catch [System.Data.SqlClient.SqlException] {
    $ex = $_.Exception
    Write-Host "✗ FAILED: SQL Connection Error" -ForegroundColor Red
    Write-Host "  SQL Error Number: $($ex.Number)"
    Write-Host "  Message: $($ex.Message)"
    
    if ($ex.InnerException) {
        Write-Host "  Inner Exception: $($ex.InnerException.Message)"
    }
    
    # Interpret specific errors
    switch ($ex.Number) {
        0 {
            Write-Host "  → LIKELY: Network connectivity or firewall issue"
            Write-Host "  → ACTION: Enable 'Allow Azure services' in SQL firewall settings"
        }
        18456 {
            Write-Host "  → LIKELY: Authentication/Login failed"
            Write-Host "  → ACTION: Check managed identity permissions on the database"
        }
        40615 {
            Write-Host "  → LIKELY: Cannot use Managed Identity (not set up on App Service)"
            Write-Host "  → ACTION: Enable Managed Identity on the Azure App Service"
        }
        default {
            Write-Host "  → Check Azure SQL Server logs for details"
        }
    }
}
catch {
    Write-Host "✗ ERROR: Unexpected error" -ForegroundColor Red
    Write-Host "  Type: $($_.Exception.GetType().Name)"
    Write-Host "  Message: $($_.Exception.Message)"
    
    if ($_.Exception.Message -like "*Active Directory*") {
        Write-Host "  → LIKELY: Active Directory/Managed Identity configuration issue"
        Write-Host "  → ACTION: Check if you have Azure CLI or AZ PowerShell module"
        Write-Host "           logged in with the correct Azure account"
    }
}

Write-Host ""
Write-Host "=== Diagnostic Summary ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "If TEST 2 (TCP) failed:"
Write-Host "  1. Go to Azure Portal, SQL Server section, then Firewall settings"
Write-Host "  2. Enable the option: 'Allow Azure services and resources to access this server'"
Write-Host "  3. Add your client IP if testing from local machine"
Write-Host ""
Write-Host "If TEST 3 (SQL Connection) failed:"
Write-Host "  1. Check if App Service has Managed Identity enabled"
Write-Host "  2. Ensure the Managed Identity has a user in the SQL database"
Write-Host "  3. Run: CREATE USER `[AppServiceName`] FROM EXTERNAL PROVIDER"
Write-Host "  4. Run: ALTER ROLE db_owner ADD MEMBER `[AppServiceName`]"
Write-Host ""
