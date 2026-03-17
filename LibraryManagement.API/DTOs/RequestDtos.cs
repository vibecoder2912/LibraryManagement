namespace LibraryManagement.API.DTOs;

public class RequestDto
{
    public int RequestID { get; set; }
    public int SenderID { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public int? BookID { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string BookAuthor { get; set; } = string.Empty;
    public string? BookCategory { get; set; }
    public string RequestType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? RequestedTitle { get; set; }
    public string? RequestedAuthor { get; set; }
    public string? RequestedCategory { get; set; }
    public int? RequestedQuantity { get; set; }
    public DateTime RequestDate { get; set; }
    public string Status { get; set; } = string.Empty; // "Chờ duyệt", "Đã duyệt", "Từ chối"
    public int StatusCode { get; set; } // 0, 1, 2
    public string? ApproverName { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int? DaysRemaining { get; set; }
    public int? OverdueDays { get; set; }
}

public class CreateRequestDto
{
    public int? BookID { get; set; }
    public string RequestType { get; set; } = string.Empty; // 'Muon', 'Tra', 'ThemSachMoi', 'TaiBan', 'GiaHan'
    public string? Description { get; set; }
    public string? RequestedTitle { get; set; }
    public string? RequestedAuthor { get; set; }
    public string? RequestedCategory { get; set; }
    public int? RequestedQuantity { get; set; }
}

public class ApproveRequestDto
{
    public int RequestID { get; set; }
}

public class RejectRequestDto
{
    public int RequestID { get; set; }
    public string? RejectReason { get; set; }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}

public class PagedResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<T> Data { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}

public class ErrorResponse
{
    public bool Success { get; set; } = false;
    public string Message { get; set; } = string.Empty;
    public string? ErrorCode { get; set; }
}
