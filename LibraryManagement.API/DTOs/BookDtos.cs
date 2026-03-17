namespace LibraryManagement.API.DTOs;

public class BookDto
{
    public int BookID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public string Display => $"{Title} ({Author}) [Còn: {AvailableQuantity}]";
}

public class CreateBookRequest
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int Quantity { get; set; }
}

public class UpdateBookStockRequest
{
    public int BookID { get; set; }
    public int QuantityChange { get; set; }
}

public class BookStatisticsDto
{
    public int BookID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public int BorrowedQuantity { get; set; }
    public int PendingBorrowRequests { get; set; }
    public decimal UsagePercentage { get; set; }
}
