using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

/// <summary>
/// Debug script to test Azure SQL Server connection and identify failures
/// Run this locally to diagnose the connection issue
/// </summary>
class DbConnectionDebug
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Azure SQL Connection Debug ===\n");

        // Connection details from appsettings.json
        string server = "library-mgmt-sql.database.windows.net";
        string database = "free-sql-db-0928977";

        Console.WriteLine($"Target Server: {server}");
        Console.WriteLine($"Target Database: {database}\n");

        // Test 1: Try Managed Identity auth (as configured in Azure)
        Console.WriteLine("TEST 1: Testing Azure AD Managed Identity Connection...");
        await TestManagedIdentityConnection(server, database);

        Console.WriteLine("\n" + new string('-', 60) + "\n");

        // Test 2: Try basic TCP connection (firewall test)
        Console.WriteLine("TEST 2: Testing basic network connectivity to SQL Server...");
        await TestBasicConnectivity(server);

        Console.WriteLine("\n" + new string('-', 60) + "\n");

        // Test 3: SQL Server discovery (check if it exists)
        Console.WriteLine("TEST 3: Attempting SQL Server discovery...");
        await TestServerDiscovery(server);
    }

    static async Task TestManagedIdentityConnection(string server, string database)
    {
        try
        {
            string connectionString = 
                $"Server=tcp:{server},1433;" +
                $"Initial Catalog={database};" +
                $"Authentication=Active Directory Default;" +
                $"Persist Security Info=False;" +
                $"MultipleActiveResultSets=False;" +
                $"Encrypt=True;" +
                $"TrustServerCertificate=False;" +
                $"Connection Timeout=30;";

            Console.WriteLine("Connection String: " + connectionString);
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                Console.WriteLine("Opening connection...");
                await conn.OpenAsync();
                
                Console.WriteLine("✓ SUCCESS: Connected to Azure SQL Server!");
                
                // Try to query
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM INFORMATION_SCHEMA.TABLES", conn))
                {
                    var result = cmd.ExecuteScalar();
                    Console.WriteLine("✓ Database is accessible and has tables");
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"✗ FAILED: {ex.Number} - {ex.Message}");
            Console.WriteLine($"  Inner Exception: {ex.InnerException?.Message}");
            
            // Interpret error codes
            switch (ex.Number)
            {
                case -2146893055:
                    Console.WriteLine("  → SSL/TLS Certificate error. Check encryption settings.");
                    break;
                case 0:
                    Console.WriteLine("  → Network error or firewall blocking.");
                    Console.WriteLine("  → Make sure 'Allow Azure services' is enabled in SQL Server firewall settings.");
                    break;
                case 18456:
                    Console.WriteLine("  → Login failed. Check credentials and database permissions.");
                    break;
                case 40615:
                    Console.WriteLine("  → Managed Identity not set up. Enable System Managed Identity on App Service.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ ERROR: {ex.GetType().Name} - {ex.Message}");
            if (ex.InnerException != null)
                Console.WriteLine($"  Inner: {ex.InnerException.Message}");
        }
    }

    static async Task TestBasicConnectivity(string server)
    {
        try
        {
            System.Net.Sockets.TcpClient client = new System.Net.Sockets.TcpClient();
            Console.WriteLine($"Attempting to connect to {server}:1433...");
            
            await client.ConnectAsync(server, 1433);
            
            Console.WriteLine("✓ SUCCESS: TCP connection to SQL Server port succeeded!");
            client.Close();
        }
        catch (System.Net.Sockets.SocketException ex)
        {
            Console.WriteLine($"✗ FAILED: {ex.Message}");
            Console.WriteLine("  → Network/Firewall issue. SQL Server is not reachable.");
            Console.WriteLine("  → Solutions:");
            Console.WriteLine("     1. Check SQL Server firewall rules");
            Console.WriteLine("     2. Enable 'Allow Azure services' in SQL Server firewall");
            Console.WriteLine("     3. Check if your local network allows outbound HTTPS on port 1433");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ ERROR: {ex.GetType().Name} - {ex.Message}");
        }
    }

    static async Task TestServerDiscovery(string server)
    {
        try
        {
            var result = System.Net.Dns.GetHostAddresses(server);
            Console.WriteLine($"✓ DNS Resolution successful:");
            foreach (var ip in result)
            {
                Console.WriteLine($"  → {server} resolves to {ip}");
            }
        }
        catch (System.Net.Sockets.SocketException ex)
        {
            Console.WriteLine($"✗ DNS Resolution FAILED: {ex.Message}");
            Console.WriteLine("  → The SQL Server hostname cannot be resolved.");
            Console.WriteLine("  → Check if the server name is correct.");
        }
    }
}
