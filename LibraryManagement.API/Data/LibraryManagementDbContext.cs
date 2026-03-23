using Microsoft.EntityFrameworkCore;
using LibraryManagement.API.Models;

namespace LibraryManagement.API.Data;

public class LibraryManagementDbContext : DbContext
{
    public LibraryManagementDbContext(DbContextOptions<LibraryManagementDbContext> options) 
        : base(options) { }

    public DbSet<Role> Roles { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Request> Requests { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Vai Trò");
            entity.HasKey(e => e.RoleID);
            entity.Property(e => e.RoleID).HasColumnName("Vai Trò ID");
            entity.Property(e => e.RoleName).HasColumnName("Tên vai trò").HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.RoleName).IsUnique();
        });

        // Account configuration
        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("Tài khoản");
            entity.HasKey(e => e.AccountID);
            entity.Property(e => e.AccountID).HasColumnName("Tài khoản ID");
            entity.Property(e => e.Username).HasColumnName("Tên đăng nhập").HasMaxLength(100).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("Mật khẩu băm").IsRequired(); // BCrypt generates ~60 character hash
            entity.Property(e => e.RoleID).HasColumnName("Vai trò ID");
            entity.Property(e => e.Status).HasColumnName("Trạng thái").HasMaxLength(20).HasDefaultValue("Hoạt động");
            entity.Property(e => e.CreatedDate).HasColumnName("Ngày tạo").HasDefaultValueSql("GETUTCDATE()");
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasOne(e => e.Role).WithMany(r => r.Accounts).HasForeignKey(e => e.RoleID);
        });

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Người dùng");
            entity.HasKey(e => e.UserID);
            entity.Property(e => e.UserID).HasColumnName("Người dùng ID");
            entity.Property(e => e.Username).HasColumnName("Tên đăng nhập").HasMaxLength(100).IsRequired();
            entity.Property(e => e.FullName).HasColumnName("Họ tên").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Email).HasColumnName("Email").HasMaxLength(100);
            entity.Property(e => e.Phone).HasColumnName("SĐT").HasMaxLength(20);
            entity.Property(e => e.UserType).HasColumnName("Loại người dùng").HasMaxLength(20);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasOne(e => e.Account).WithOne(a => a.User).HasForeignKey<User>(e => e.Username).HasPrincipalKey<Account>(e => e.Username);
        });

        // Book configuration
        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("Sách");
            entity.HasKey(e => e.BookID);
            entity.Property(e => e.BookID).HasColumnName("Sách ID");
            entity.Property(e => e.Title).HasColumnName("Tiêu đề").HasMaxLength(300).IsRequired();
            entity.Property(e => e.Author).HasColumnName("Tác giả").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Category).HasColumnName("Thể loại").HasMaxLength(100);
            entity.Property(e => e.TotalQuantity).HasColumnName("Số lượng tổng").HasDefaultValue(0);
            entity.Property(e => e.AvailableQuantity).HasColumnName("Số lượng còn").HasDefaultValue(0);
        });

        // Request configuration
        modelBuilder.Entity<Request>(entity =>
        {
            entity.ToTable("Yêu cầu");
            entity.HasKey(e => e.RequestID);
            entity.Property(e => e.RequestID).HasColumnName("Yêu cầu ID");
            entity.Property(e => e.SenderID).HasColumnName("Người gửi ID");
            entity.Property(e => e.BookID).HasColumnName("Sách ID");
            entity.Property(e => e.RequestType).HasColumnName("Loại yêu cầu").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Description).HasColumnName("Mô tả").HasMaxLength(5000);
            entity.Property(e => e.RequestedTitle).HasColumnName("Tiêu đề yêu cầu").HasMaxLength(300);
            entity.Property(e => e.RequestedAuthor).HasColumnName("Tác giả yêu cầu").HasMaxLength(200);
            entity.Property(e => e.RequestedCategory).HasColumnName("Thể loại yêu cầu").HasMaxLength(100);
            entity.Property(e => e.RequestedQuantity).HasColumnName("Số lượng yêu cầu");
            entity.Property(e => e.RequestDate).HasColumnName("Ngày yêu cầu").HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.Status).HasColumnName("Trạng thái").HasDefaultValue(0);
            entity.Property(e => e.ApproverID).HasColumnName("Người duyệt ID");
            entity.Property(e => e.ApprovalDate).HasColumnName("Ngày duyệt");
            entity.Property(e => e.DueDate).HasColumnName("Hạn trả");
            entity.Property(e => e.ReturnDate).HasColumnName("Ngày trả");

            // Foreign key relationships
            entity.HasOne(e => e.Sender)
                .WithMany(u => u.SentRequests)
                .HasForeignKey(e => e.SenderID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Book)
                .WithMany(b => b.Requests)
                .HasForeignKey(e => e.BookID)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Approver)
                .WithMany(u => u.ApprovedRequests)
                .HasForeignKey(e => e.ApproverID)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // RefreshToken configuration
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("Làm Mới Token");
            entity.HasKey(e => e.RefreshTokenID);
            entity.Property(e => e.RefreshTokenID).HasColumnName("Làm Mới Token ID");
            entity.Property(e => e.AccountID).HasColumnName("Tài khoản ID");
            entity.Property(e => e.Token).HasColumnName("Token").IsRequired();
            entity.Property(e => e.ExpiryDate).HasColumnName("Thời gian hết hạn").IsRequired();
            entity.Property(e => e.CreatedDate).HasColumnName("Ngày tạo").HasDefaultValueSql("GETUTCDATE()");
            entity.HasOne(e => e.Account)
                .WithMany()
                .HasForeignKey(e => e.AccountID)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.Token).IsUnique();
        });
    }
}
