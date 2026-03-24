using System;

// Utility for generating BCrypt hash from plain password.
// Usage: run as separate small helper; type a password and receive its bcrypt hash.
// This uses the same hashing scheme used in the app for registration and password changes.

public static class HashPasswordUtility
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== bcrypt password hash helper ===");

        if (args.Length > 0)
        {
            var plain = args[0];
            PrintHash(plain);
            return;
        }

        while (true)
        {
            Console.Write("Enter password (or blank to exit): ");
            string? password = Console.ReadLine();
            if (string.IsNullOrEmpty(password))
            {
                break;
            }

            PrintHash(password);
            Console.WriteLine();
        }

        Console.WriteLine("Exiting.");
    }

    private static void PrintHash(string password)
    {
        try
        {
            string hashed = BCrypt.Net.BCrypt.HashPassword(password);
            Console.WriteLine($"Password: {password}");
            Console.WriteLine($"Bcrypt hash: {hashed}");
            Console.WriteLine("Verify example: bcrypt verify -> " + BCrypt.Net.BCrypt.Verify(password, hashed));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating hash: {ex.Message}");
        }
    }
}
