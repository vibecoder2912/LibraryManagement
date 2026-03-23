using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using LibraryManagement.API.Models;
using LibraryManagement.API.DTOs;

namespace LibraryManagement.API.Data.Repositories;

public class AdminRepository
{
    private readonly LibraryManagementDbContext _context;
    private readonly ILogger<AdminRepository> _logger;

    public AdminRepository(LibraryManagementDbContext context, ILogger<AdminRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all users with their account information
    /// </summary>
    public async Task<List<AdminUserDto>> GetAllUsersAsync()
    {
        try
        {
            var users = await _context.Users
                .Include(u => u.Account)
                .Select(u => new AdminUserDto
                {
                    UserID = u.UserID,
                    Username = u.Username,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone,
                    UserType = u.UserType,
                    AccountStatus = u.Account != null ? u.Account.Status : "Unknown"
                })
                .OrderBy(u => u.UserType)
                .ThenBy(u => u.FullName)
                .ToListAsync();

            return users;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all users");
            throw;
        }
    }

    /// <summary>
    /// Get a specific user by ID
    /// </summary>
    public async Task<AdminUserDto?> GetUserByIdAsync(int userId)
    {
        try
        {
            var user = await _context.Users
                .Include(u => u.Account)
                .Where(u => u.UserID == userId)
                .Select(u => new AdminUserDto
                {
                    UserID = u.UserID,
                    Username = u.Username,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone,
                    UserType = u.UserType,
                    AccountStatus = u.Account != null ? u.Account.Status : "Unknown"
                })
                .FirstOrDefaultAsync();

            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// Delete a user and their associated account
    /// </summary>
    public async Task<(bool Success, string Message)> DeleteUserAsync(int userId)
    {
        try
        {
            var user = await _context.Users
                .Include(u => u.Account)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user == null)
            {
                return (false, "Người dùng không được tìm thấy.");
            }

            // Check if user has active requests
            var activeRequests = await _context.Requests
                .Where(r => r.SenderID == userId && r.Status == 0)
                .CountAsync();

            if (activeRequests > 0)
            {
                return (false, "Không thể xóa người dùng có yêu cầu chưa được xử lý. Vui lòng xử lý yêu cầu trước.");
            }

            // Remove account if exists
            if (user.Account != null)
            {
                _context.Accounts.Remove(user.Account);
            }

            // Remove user
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User {UserId} deleted successfully", userId);
            return (true, "Người dùng đã được xóa thành công.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}", userId);
            return (false, $"Lỗi xóa người dùng: {ex.Message}");
        }
    }

    /// <summary>
    /// Get dashboard statistics for admin dashboard
    /// </summary>
    public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
    {
        try
        {
            var totalBooks = await _context.Books.CountAsync();
            var totalUsers = await _context.Users.CountAsync();
            var activeBorrows = await _context.Requests
                .Where(r => r.RequestType == "Muon" && r.Status == 1)
                .CountAsync();
            var pendingRequests = await _context.Requests
                .Where(r => r.Status == 0)
                .CountAsync();
            var overdueBooks = await _context.Requests
                .Where(r => r.RequestType == "Muon" && r.Status == 1 && r.DueDate < DateTime.Now)
                .CountAsync();
            var totalRequests = await _context.Requests.CountAsync();

            return new DashboardStatisticsDto
            {
                TotalBooks = totalBooks,
                TotalUsers = totalUsers,
                ActiveBorrows = activeBorrows,
                PendingRequests = pendingRequests,
                OverdueBooks = overdueBooks,
                TotalRequests = totalRequests
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching dashboard statistics");
            throw;
        }
    }

    /// <summary>
    /// Get users by role/user type
    /// </summary>
    public async Task<List<AdminUserDto>> GetUsersByTypeAsync(string userType)
    {
        try
        {
            var users = await _context.Users
                .Include(u => u.Account)
                .Where(u => u.UserType == userType)
                .Select(u => new AdminUserDto
                {
                    UserID = u.UserID,
                    Username = u.Username,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone,
                    UserType = u.UserType,
                    AccountStatus = u.Account != null ? u.Account.Status : "Unknown"
                })
                .OrderBy(u => u.FullName)
                .ToListAsync();

            return users;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching users by type {UserType}", userType);
            throw;
        }
    }

    /// <summary>
    /// Update user information (non-authentication fields)
    /// </summary>
    public async Task<(bool Success, string Message)> UpdateUserAsync(UpdateUserDto updateDto)
    {
        try
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserID == updateDto.UserID);

            if (user == null)
            {
                return (false, "Người dùng không được tìm thấy.");
            }

            user.FullName = updateDto.FullName;
            user.Email = updateDto.Email;
            user.Phone = updateDto.Phone;
            if (!string.IsNullOrEmpty(updateDto.UserType))
                user.UserType = updateDto.UserType;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User {UserId} updated successfully", updateDto.UserID);
            return (true, "Thông tin người dùng đã được cập nhật.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", updateDto.UserID);
            return (false, $"Lỗi cập nhật người dùng: {ex.Message}");
        }
    }

    /// <summary>
    /// Reset user password to new password
    /// </summary>
    public async Task<(bool Success, string Message)> ResetUserPasswordAsync(int userId, string newPassword)
    {
        try
        {
            var user = await _context.Users
                .Include(u => u.Account)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user == null)
            {
                return (false, "Người dùng không được tìm thấy.");
            }

            if (user.Account == null)
            {
                return (false, "Tài khoản không tồn tại.");
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return (false, "Mật khẩu không được để trống.");
            }

            // Hash the new password using BCrypt
            user.Account.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

            _context.Accounts.Update(user.Account);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Password reset for user {UserId}", userId);
            return (true, "Mật khẩu đã được đặt lại thành công.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for user {UserId}", userId);
            return (false, $"Lỗi đặt lại mật khẩu: {ex.Message}");
        }
    }
}
