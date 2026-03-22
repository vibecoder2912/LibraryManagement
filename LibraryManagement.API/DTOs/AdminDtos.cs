namespace LibraryManagement.API.DTOs;

public class AdminUserDto
{
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? UserType { get; set; }
    public string AccountStatus { get; set; } = "Active";
}

public class DashboardStatisticsDto
{
    public int TotalBooks { get; set; }
    public int TotalUsers { get; set; }
    public int ActiveBorrows { get; set; }
    public int PendingRequests { get; set; }
    public int OverdueBooks { get; set; }
    public int TotalRequests { get; set; }
}

public class CreateUserDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? UserType { get; set; } // 'Student', 'Lecturer', 'Librarian', 'Admin'
}

public class UpdateUserDto
{
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? UserType { get; set; }
}

public class DeleteUserResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class ResetPasswordDto
{
    public int UserID { get; set; }
    public string NewPassword { get; set; } = string.Empty;
}
