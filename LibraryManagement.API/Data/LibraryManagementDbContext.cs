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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleID);
            entity.Property(e => e.RoleName).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.RoleName).IsUnique();
        });

        // Account configuration
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.AccountID);
            entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.PasswordHash).IsRequired(); // BCrypt generates ~60 character hash
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
            entity.HasOne(e => e.Role).WithMany(r => r.Accounts).HasForeignKey(e => e.RoleID);
        });

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserID);
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.UserType).HasMaxLength(20);
            entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasOne(e => e.Account).WithOne(a => a.User).HasForeignKey<User>(e => e.Username).HasPrincipalKey<Account>(e => e.Username);
        });

        // Book configuration
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookID);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Author).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.TotalQuantity).HasDefaultValue(0);
            entity.Property(e => e.AvailableQuantity).HasDefaultValue(0);
        });

        // Request configuration
        modelBuilder.Entity<Request>(entity =>
        {
            entity.HasKey(e => e.RequestID);
            entity.Property(e => e.RequestType).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.RequestedTitle).HasMaxLength(200);
            entity.Property(e => e.RequestedAuthor).HasMaxLength(100);
            entity.Property(e => e.RequestedCategory).HasMaxLength(50);
            entity.Property(e => e.RequestDate).HasDefaultValueSql("GETDATE()");
            entity.Property(e => e.Status).HasDefaultValue(0);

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
    }
}
