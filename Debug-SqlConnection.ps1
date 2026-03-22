# Azure SQL Connection Debug Script

Write-Host "=== Azure SQL Server Connection Test ===" -ForegroundColor Cyan
$server = "library-mgmt-sql.database.windows.net"
$database = "free-sql-db-0928977"

Write-Host "Server: $server"
Write-Host "Database: $database"
Write-Host ""

# Test 1: DNS
Write-Host "TEST 1: DNS Resolution..." -ForegroundColor Yellow
try {
    $ips = [System.Net.Dns]::GetHostAddresses($server)
    Write-Host "OK: $server resolves to $($ips[0])" -ForegroundColor Green
} catch {
    Write-Host "FAILED: Cannot resolve $server" -ForegroundColor Red
    exit
}

# Test 2: TCP Connection
Write-Host ""
Write-Host "TEST 2: TCP Port 1433 Connectivity..." -ForegroundColor Yellow
try {
    $tcp = New-Object System.Net.Sockets.TcpClient
    $tcp.Connect($server, 1433)
    $tcp.Close()
    Write-Host "OK: TCP connection successful" -ForegroundColor Green
} catch {
    Write-Host "FAILED: Cannot connect to port 1433" -ForegroundColor Red
    Write-Host "Reason: $($_.Exception.Message)"
    Write-Host ""
    Write-Host "ACTION NEEDED:" -ForegroundColor Yellow
    Write-Host "1. Go to Azure Portal"
    Write-Host "2. SQL Server -> Firewall settings"
    Write-Host "3. Enable: Allow Azure services and resources"
    exit
}

# Test 3: SQL Connection
Write-Host ""
Write-Host "TEST 3: SQL Database Connection..." -ForegroundColor Yellow

[System.Reflection.Assembly]::LoadWithPartialName("System.Data.SqlClient") | Out-Null

$connString = "Server=tcp:$server,1433;Initial Catalog=$database;Authentication=Active Directory Default;Encrypt=True;TrustServerCertificate=False;Connection Timeout=15;"

try {
    $conn = New-Object System.Data.SqlClient.SqlConnection($connString)
    $conn.Open()
    Write-Host "OK: SQL Connection successful" -ForegroundColor Green
    
    $cmd = New-Object System.Data.SqlClient.SqlCommand("SELECT 1", $conn)
    $result = $cmd.ExecuteScalar()
    Write-Host "OK: Database query successful" -ForegroundColor Green
    
    $conn.Close()
} catch {
    Write-Host "FAILED: Cannot connect to SQL Database" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)"
    Write-Host ""
    Write-Host "Possible Issues:" -ForegroundColor Yellow
    if ($_.Exception.Message -like "*Active Directory*") {
        Write-Host "- Managed Identity not configured"
        Write-Host "- Enable Managed Identity on App Service"
    }
    if ($_.Exception.Message -like "*login*") {
        Write-Host "- Login/Permission denied"
        Write-Host "- Check if user exists in database"
    }
    if ($_.Exception.Message -like "*timeout*") {
        Write-Host "- Connection timeout"
        Write-Host "- Check firewall settings"
    }
}

Write-Host ""
Write-Host "=== Test Complete ===" -ForegroundColor Cyan
