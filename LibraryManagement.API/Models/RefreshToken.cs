namespace LibraryManagement.API.Models;

public class RefreshToken
{
    public int RefreshTokenID { get; set; }
    public int AccountID { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? RevokedDate { get; set; }
    public bool IsRevoked => RevokedDate != null;
    public bool IsExpired => DateTime.UtcNow > ExpiryDate;
    public bool IsValid => !IsRevoked && !IsExpired;

    // Navigation property
    public virtual Account? Account { get; set; }
}
