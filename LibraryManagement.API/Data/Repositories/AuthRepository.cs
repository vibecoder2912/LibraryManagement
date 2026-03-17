using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using LibraryManagement.API.Models;
using LibraryManagement.API.DTOs;

namespace LibraryManagement.API.Data.Repositories;

public class AuthRepository
{
    private readonly LibraryManagementDbContext _context;
    private readonly ILogger<AuthRepository> _logger;

    public AuthRepository(LibraryManagementDbContext context, ILogger<AuthRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(bool Success, User? User, string ErrorMessage)> LoginAsync(string username, string password)
    {
        try
        {
            var account = await _context.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Username == username);

            if (account == null)
            {
                return (false, null, "Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            if (account.Status == "Locked")
            {
                return (false, null, "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.");
            }

            if (!BCrypt.Net.BCrypt.Verify(password, account.Password))
            {
                return (false, null, "Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return (false, null, "Thông tin người dùng không được tìm thấy.");
            }

            return (true, user, "");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for user {Username}", username);
            return (false, null, "Lỗi đăng nhập. Vui lòng thử lại.");
        }
    }

    public async Task<(bool Success, string ErrorMessage)> RegisterAsync(
        string username, string password, string fullName, string? email, 
        string? phone, string roleName)
    {
        try
        {
            // Check if username already exists
            var existingAccount = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Username == username);

            if (existingAccount != null)
            {
                return (false, "Tên đăng nhập đã tồn tại.");
            }

            // Get role
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == roleName);

            if (role == null)
            {
                return (false, "Vai trò không tồn tại.");
            }

            // Determine UserType from role name
            var userType = roleName switch
            {
                "Student" => "Student",
                "Lecturer" => "Lecturer",
                "Librarian" => "Librarian",
                "Admin" => "Admin",
                _ => null
            };

            // Hash password
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            // Create account and user
            var account = new Account
            {
                Username = username,
                Password = REMOVED
                RoleID = role.RoleID,
                Status = "Active"
            };

            var user = new User
            {
                Username = username,
                FullName = fullName,
                Email = email,
                Phone = phone,
                UserType = userType
            };

            _context.Accounts.Add(account);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return (true, "");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for user {Username}", username);
            return (false, "Lỗi đăng ký. Vui lòng thử lại.");
        }
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        try
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user {Username}", username);
            return null;
        }
    }

    public async Task<User?> GetUserByIdAsync(int userId)
    {
        try
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.UserID == userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user {UserId}", userId);
            return null;
        }
    }

    public async Task<Role?> GetRoleByNameAsync(string roleName)
    {
        try
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == roleName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching role {RoleName}", roleName);
            return null;
        }
    }
}
