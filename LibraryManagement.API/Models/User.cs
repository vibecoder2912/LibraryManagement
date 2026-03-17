namespace LibraryManagement.API.Models;

public class User
{
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? UserType { get; set; } // 'Student', 'Lecturer', 'Librarian', 'Admin'
    public string Username { get; set; } = string.Empty;

    // Navigation properties
    public Account? Account { get; set; }
    public ICollection<Request> SentRequests { get; set; } = new List<Request>();
    public ICollection<Request> ApprovedRequests { get; set; } = new List<Request>();
}
