namespace LibraryManagement.API.Models;

public class Account
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int RoleID { get; set; }
    public string Status { get; set; } = "Active"; // 'Active' or 'Locked'

    // Navigation properties
    public Role? Role { get; set; }
    public User? User { get; set; }
}
