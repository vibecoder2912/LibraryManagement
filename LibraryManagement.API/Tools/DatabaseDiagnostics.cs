using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagement.API.Tools;

/// <summary>
/// Diagnostic tool to identify database issues causing login failures.
/// Run this to check for common problems:
/// - NULL passwords in database
/// - Missing accounts
/// - Mismatched column names
/// - Authentication failures
/// </summary>
public static class DatabaseDiagnostics
{
    public static void RunFullDiagnostics(string connectionString)
    {
        Console.WriteLine("=== Database Diagnostics Tool ===\n");

        try
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            Console.WriteLine("✅ Database connection successful\n");

            // Check 1: Verify table structure
            CheckTableStructure(conn);

            // Check 2: Count records
            CountRecords(conn);

            // Check 3: Check for NULL passwords
            CheckNullPasswords(conn);

            // Check 4: Check BCrypt format
            CheckBCryptPasswords(conn);

            // Check 5: Check Account-User relationship
            CheckAccountUserRelationship(conn);

            // Check 6: Test sample login
            TestSampleLogin(conn);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }

    private static void CheckTableStructure(SqlConnection conn)
    {
        Console.WriteLine("1. Checking Table Structure...");

        var query = @"
            SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_NAME = 'Accounts'
            ORDER BY ORDINAL_POSITION";

        using var cmd = new SqlCommand(query, conn);
        using var reader = cmd.ExecuteReader();

        var columns = new List<(string Name, string Type, bool Nullable)>();
        while (reader.Read())
        {
            columns.Add((
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2) == "YES"
            ));
        }

        if (columns.Count == 0)
        {
            Console.WriteLine("   ❌ Accounts table not found!");
            return;
        }

        Console.WriteLine("   Columns in [Accounts]:");
        foreach (var (name, type, nullable) in columns)
        {
            string nullStr = nullable ? "NULL" : "NOT NULL";
            Console.WriteLine($"   - {name}: {type} ({nullStr})");
        }

        // Validate expected columns
        bool hasPasswordHash = columns.Any(c => c.Name == "PasswordHash");
        bool hasOldPassword = columns.Any(c => c.Name == "Password");

        if (hasPasswordHash)
            Console.WriteLine("   ✅ PasswordHash column found (correct)\n");
        else if (hasOldPassword)
            Console.WriteLine("   ⚠️ Found old 'Password' column - needs migration!\n");
        else
            Console.WriteLine("   ❌ No password column found!\n");
    }

    private static void CountRecords(SqlConnection conn)
    {
        Console.WriteLine("2. Record Counts...");

        var queries = new[]
        {
            ("Accounts", "SELECT COUNT(*) FROM Accounts"),
            ("Users", "SELECT COUNT(*) FROM Users"),
            ("Roles", "SELECT COUNT(*) FROM Roles")
        };

        foreach (var (tableName, query) in queries)
        {
            using var cmd = new SqlCommand(query, conn);
            int count = (int)cmd.ExecuteScalar();
            Console.WriteLine($"   {tableName}: {count} records");
        }

        Console.WriteLine();
    }

    private static void CheckNullPasswords(SqlConnection conn)
    {
        Console.WriteLine("3. Checking for NULL Passwords...");

        var query = @"
            SELECT COUNT(*) as NullPasswordCount
            FROM Accounts
            WHERE PasswordHash IS NULL OR PasswordHash = ''";

        using var cmd = new SqlCommand(query, conn);
        int nullCount = (int)cmd.ExecuteScalar();

        if (nullCount > 0)
        {
            Console.WriteLine($"   ❌ Found {nullCount} accounts with NULL/empty PasswordHash!");
            Console.WriteLine("      These accounts CANNOT log in.\n");
        }
        else
        {
            Console.WriteLine("   ✅ All accounts have PasswordHash values\n");
        }
    }

    private static void CheckBCryptPasswords(SqlConnection conn)
    {
        Console.WriteLine("4. Checking Password Hash Format...");

        var query = @"
            SELECT Username, PasswordHash
            FROM Accounts
            ORDER BY Username";

        using var cmd = new SqlCommand(query, conn);
        using var reader = cmd.ExecuteReader();

        int bcryptCount = 0;
        int plainTextCount = 0;
        var passwords = new List<(string Username, string Hash, bool IsBCrypt)>();

        while (reader.Read())
        {
            string username = reader.GetString(0);
            string hash = reader.IsDBNull(1) ? "" : reader.GetString(1);

            bool isBCrypt = hash.StartsWith("$2a$") || hash.StartsWith("$2b$") || hash.StartsWith("$2y$");
            passwords.Add((username, hash, isBCrypt));

            if (isBCrypt)
                bcryptCount++;
            else if (!string.IsNullOrEmpty(hash))
                plainTextCount++;
        }

        Console.WriteLine($"   BCrypt hashes: {bcryptCount}");
        Console.WriteLine($"   Plain-text passwords: {plainTextCount}");
        Console.WriteLine($"   Total accounts: {passwords.Count}");

        if (plainTextCount > 0)
        {
            Console.WriteLine($"\n   ⚠️ WARNING: {plainTextCount} plain-text passwords found!");
            Console.WriteLine("      Run HashExistingPasswords.Run() to hash them.\n");
        }
        else
        {
            Console.WriteLine("   ✅ All passwords are BCrypt hashed\n");
        }
    }

    private static void CheckAccountUserRelationship(SqlConnection conn)
    {
        Console.WriteLine("5. Checking Account-User Relationship...");

        var query = @"
            SELECT 
                COUNT(DISTINCT a.Username) as AccountCount,
                COUNT(DISTINCT u.Username) as UserCount,
                COUNT(CASE WHEN u.Username IS NOT NULL THEN 1 END) as MatchedUsers
            FROM Accounts a
            LEFT JOIN Users u ON a.Username = u.Username";

        using var cmd = new SqlCommand(query, conn);
        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            int accountCount = reader.GetInt32(0);
            int userCount = reader.GetInt32(1);
            int matched = reader.GetInt32(2);

            Console.WriteLine($"   Accounts: {accountCount}");
            Console.WriteLine($"   Users: {userCount}");
            Console.WriteLine($"   Matched (both Account and User): {matched}");

            if (matched == accountCount && accountCount == userCount)
            {
                Console.WriteLine("   ✅ All accounts have matching user profiles\n");
            }
            else
            {
                Console.WriteLine("   ❌ Account-User mismatch detected!");
                Console.WriteLine("      This will cause login failures!\n");
            }
        }
    }

    private static void TestSampleLogin(SqlConnection conn)
    {
        Console.WriteLine("6. Sample Data...");

        var query = @"
            SELECT TOP 1 
                a.Username,
                a.PasswordHash,
                a.Status,
                u.FullName,
                r.RoleName
            FROM Accounts a
            LEFT JOIN Users u ON a.Username = u.Username
            LEFT JOIN Roles r ON a.RoleID = r.RoleID";

        using var cmd = new SqlCommand(query, conn);
        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            string username = reader.GetString(0);
            string passwordHash = reader.IsDBNull(1) ? "(NULL)" : reader.GetString(1).Substring(0, Math.Min(20, reader.GetString(1).Length)) + "...";
            string status = reader.IsDBNull(2) ? "(NULL)" : reader.GetString(2);
            string fullName = reader.IsDBNull(3) ? "(NULL)" : reader.GetString(3);
            string roleName = reader.IsDBNull(4) ? "(NULL)" : reader.GetString(4);

            Console.WriteLine($"   Sample Account: {username}");
            Console.WriteLine($"   - Password Hash: {passwordHash}");
            Console.WriteLine($"   - Status: {status}");
            Console.WriteLine($"   - Full Name: {fullName}");
            Console.WriteLine($"   - Role: {roleName}");
        }
        else
        {
            Console.WriteLine("   ❌ No accounts found in database!");
        }

        Console.WriteLine();
    }

    /// <summary>
    /// Run this from Program.cs startup to auto-check database health
    /// </summary>
    public static void AutoDiagnostics(string connectionString)
    {
        try
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            // Quick health check
            var query = "SELECT COUNT(*) FROM Accounts WHERE PasswordHash IS NULL OR PasswordHash = ''";
            using var cmd = new SqlCommand(query, conn);
            int nullPasswordCount = (int)cmd.ExecuteScalar();

            if (nullPasswordCount > 0)
            {
                Console.WriteLine($"[DATABASE] ⚠️ WARNING: {nullPasswordCount} accounts have NULL passwords!");
                Console.WriteLine("[DATABASE] This will cause login failures!");
            }

            // Check for plain-text passwords
            query = @"
                SELECT COUNT(*) FROM Accounts 
                WHERE PasswordHash NOT LIKE '$2a$%' 
                AND PasswordHash NOT LIKE '$2b$%'
                AND PasswordHash NOT LIKE '$2y$%'
                AND PasswordHash IS NOT NULL";

            using var cmd2 = new SqlCommand(query, conn);
            int plainTextCount = (int)cmd2.ExecuteScalar();

            if (plainTextCount > 0)
            {
                Console.WriteLine($"[DATABASE] ⚠️ WARNING: {plainTextCount} accounts have plain-text passwords!");
                Console.WriteLine("[DATABASE] Run HashExistingPasswords.Run() to hash them.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DATABASE] Error during health check: {ex.Message}");
        }
    }
}
