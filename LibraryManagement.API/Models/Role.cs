namespace LibraryManagement.API.Models;

public class Role
{
    public int RoleID { get; set; }
    public string RoleName { get; set; } = string.Empty;

    // Navigation property
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}
