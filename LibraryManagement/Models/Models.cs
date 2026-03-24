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

// API Response Wrappers
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}

public class LoginResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public string? RefreshToken { get; set; }
    public UserDto? User { get; set; }
}

public class RefreshTokenResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public string? RefreshToken { get; set; }
}

public class UserDto
{
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? UserType { get; set; }
    public string? RoleName { get; set; }
}

public class BookDto
{
    public int BookID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
}

public class RequestDto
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
    public string SenderName { get; set; } = string.Empty;
    public string? BookTitle { get; set; }
    public string? ApproverName { get; set; }
    public string? BookAuthor { get; set; }
    public string? BookCategory { get; set; }
    
    // Computed properties for overdue tracking
    public int? DaysRemaining => DueDate.HasValue ? (int)(DueDate.Value.Date - DateTime.Now.Date).TotalDays : null;
    public int? OverdueDays => DaysRemaining < 0 ? Math.Abs(DaysRemaining.Value) : null;
}

public class AdminUserDto
{
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string UserType { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}

public class BookStatisticsDto
{
    public int BookID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public int BorrowedQuantity { get; set; }
    public int PendingRequestCount { get; set; }
}

public class UpdateUserDto
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
}
