namespace LibraryManagement.Models;

public class Book
{
    public int BookID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public string Display => $"{Title} ({Author}) [Còn: {AvailableQuantity}]";
}

public class User
{
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string UserType { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
}

public class Request
{
    public int RequestID { get; set; }
    public int SenderID { get; set; }
    public int? BookID { get; set; }
    public string RequestType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? RequestedTitle { get; set; }
    public string? RequestedAuthor { get; set; }
    public string? RequestedCategory { get; set; }
    public int? RequestedQuantity { get; set; }
    public DateTime RequestDate { get; set; }
    public int Status { get; set; }
    public int? ApproverID { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}

public class AccountInfo
{
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Display => $"{Username} ({Role})";
}
