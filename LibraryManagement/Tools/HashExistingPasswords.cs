using Microsoft.Data.SqlClient;

namespace LibraryManagement.Tools;

/// <summary>
/// One-time utility to hash existing plain-text passwords in the database.
/// Run this ONCE after deploying the BCrypt-enabled code.
/// Call HashExistingPasswords.Run() from a temporary button or console.
/// </summary>
public static class HashExistingPasswords
{
    public static void Run()
    {
        string connectionString = AppConfig.ConnectionString;

        Console.WriteLine("=== Password Hash Migration Tool ===");
        Console.WriteLine("This will hash all existing plain-text passwords with BCrypt.");
        Console.Write("Continue? (y/n): ");

        if (Console.ReadLine()?.Trim().ToLower() != "y")
        {
            Console.WriteLine("Aborted.");
            return;
        }

        using var conn = new SqlConnection(connectionString);
        conn.Open();

        using var readCmd = new SqlCommand("SELECT [Tên đăng nhập], [Mật khẩu băm] FROM [Tài khoản]", conn);
        using var reader = readCmd.ExecuteReader();

        var accounts = new List<(string Username, string Password)>();
        while (reader.Read())
        {
            accounts.Add((reader.GetString(0), reader.GetString(1)));
        }
        reader.Close();

        int updated = 0;
        int skipped = 0;

        foreach (var (username, password) in accounts)
        {
            if (password.StartsWith("$2a$") || password.StartsWith("$2b$") || password.StartsWith("$2y$"))
            {
                skipped++;
                continue;
            }

            string hashed = BCrypt.Net.BCrypt.HashPassword(password);

            using var updateCmd = new SqlCommand(
                "UPDATE [Tài khoản] SET [Mật khẩu băm] = REMOVED WHERE [Tên đăng nhập] = @Username", conn);
            updateCmd.Parameters.AddWithValue("REMOVED", hashed);
            updateCmd.Parameters.AddWithValue("@Username", username);
            updateCmd.ExecuteNonQuery();

            Console.WriteLine($"  Hashed: {username}");
            updated++;
        }

        Console.WriteLine($"\nDone. Updated: {updated}, Skipped (already hashed): {skipped}");
    }
}
