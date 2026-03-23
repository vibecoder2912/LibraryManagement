namespace LibraryManagement.API.Models;

public class Account
{
    public int AccountID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty; // BCrypt hashed password (NOT plain text)
    public int RoleID { get; set; }
    public string Status { get; set; } = "Active"; // 'Active' or 'Locked'
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Role? Role { get; set; }
    public User? User { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
