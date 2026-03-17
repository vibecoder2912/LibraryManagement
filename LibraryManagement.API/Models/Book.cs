namespace LibraryManagement.API.Models;

public class Book
{
    public int BookID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }

    // Navigation property
    public ICollection<Request> Requests { get; set; } = new List<Request>();
}
