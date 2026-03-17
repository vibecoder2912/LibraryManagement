namespace LibraryManagement.API.Models;

public class Request
{
    public int RequestID { get; set; }
    public int SenderID { get; set; }
    public int? BookID { get; set; }
    public string RequestType { get; set; } = string.Empty; // 'Muon', 'Tra', 'ThemSachMoi', 'TaiBan', 'GiaHan'
    public string? Description { get; set; }
    public string? RequestedTitle { get; set; }
    public string? RequestedAuthor { get; set; }
    public string? RequestedCategory { get; set; }
    public int? RequestedQuantity { get; set; }
    public DateTime RequestDate { get; set; }
    public int Status { get; set; } // 0: Pending, 1: Approved, 2: Rejected
    public int? ApproverID { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    // Navigation properties
    public User? Sender { get; set; }
    public Book? Book { get; set; }
    public User? Approver { get; set; }
}
