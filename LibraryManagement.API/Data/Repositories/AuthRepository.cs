using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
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
            _logger.LogInformation("[AUTH] Login attempt for username: {Username}", username);

            // Step 1: Query database for account
            _logger.LogDebug("[AUTH] Querying database for account with username: {Username}", username);
            var account = await _context.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Username == username);

            if (account == null)
            {
                _logger.LogWarning("[AUTH] Login failed: Account not found for username {Username}", username);
                return (false, null, "Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            _logger.LogDebug("[AUTH] Account found for {Username}. Status: {Status}", username, account.Status);

            // Step 2: Check if account is locked
            if (account.Status == "Locked")
            {
                _logger.LogWarning("[AUTH] Login failed: Account locked for username {Username}", username);
                return (false, null, "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.");
            }

            // Step 3: Verify password (BCrypt)
            _logger.LogDebug("[AUTH] Verifying password for {Username}. PasswordHash exists: {HasHash}", 
                username, !string.IsNullOrEmpty(account.PasswordHash));

            if (string.IsNullOrEmpty(account.PasswordHash))
            {
                _logger.LogError("[AUTH] Critical error: PasswordHash is empty for account {Username}. " +
                    "Database may have NULL password or needs migration.", username);
                return (false, null, "Lỗi hệ thống: Tài khoản không được cấu hình đúng. Vui lòng liên hệ quản trị viên.");
            }

            bool passwordMatches = BCrypt.Net.BCrypt.Verify(password, account.PasswordHash);
            _logger.LogDebug("[AUTH] Password verification result for {Username}: {Result}", username, passwordMatches);

            if (!passwordMatches)
            {
                _logger.LogWarning("[AUTH] Login failed: Password mismatch for username {Username}", username);
                return (false, null, "Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            // Step 4: Query user profile
            _logger.LogDebug("[AUTH] Password correct. Querying user profile for {Username}", username);
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                _logger.LogError("[AUTH] Critical error: User profile not found for username {Username} " +
                    "even though account exists. Database integrity issue.", username);
                return (false, null, "Thông tin người dùng không được tìm thấy. Vui lòng liên hệ quản trị viên.");
            }

            _logger.LogInformation("[AUTH] Login successful for username {Username}. User ID: {UserId}, Role: {Role}", 
                username, user.UserID, account.Role?.RoleName ?? "Unknown");

            return (true, user, "");
        }
        catch (SqlException sqlEx)
        {
            _logger.LogError(sqlEx, "[AUTH] Database error during login for {Username}. SQL Error Number: {ErrorNumber}", 
                username, sqlEx.Number);
            return (false, null, $"Lỗi cơ sở dữ liệu: {sqlEx.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[AUTH] Unexpected error during login for {Username}. Exception: {Message}", 
                username, ex.Message);
            return (false, null, "Lỗi đăng nhập không xác định. Vui lòng thử lại hoặc liên hệ quản trị viên.");
        }
    }

    public async Task<(bool Success, string ErrorMessage)> RegisterAsync(
        string username, string password, string fullName, string? email, 
        string? phone, string roleName)
    {
        try
        {
            _logger.LogInformation("[REGISTER] Registration attempt for username: {Username}, Role: {Role}", username, roleName);

            // Step 1: Validate input parameters
            if (string.IsNullOrWhiteSpace(username))
            {
                _logger.LogWarning("[REGISTER] Validation failed: Username is empty");
                return (false, "Username cannot be empty");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("[REGISTER] Validation failed: Password is empty");
                return (false, "Password cannot be empty");
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                _logger.LogWarning("[REGISTER] Validation failed: Full name is empty");
                return (false, "Full name cannot be empty");
            }

            if (string.IsNullOrWhiteSpace(roleName))
            {
                _logger.LogWarning("[REGISTER] Validation failed: Role name is empty");
                return (false, "Role name cannot be empty");
            }

            // Step 2: Check if username already exists
            _logger.LogDebug("[REGISTER] Checking if username {Username} already exists", username);
            var existingAccount = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Username == username);

            if (existingAccount != null)
            {
                _logger.LogWarning("[REGISTER] Username {Username} already exists", username);
                return (false, $"Username '{username}' is already taken. Please choose a different username.");
            }

            // Step 3: Get role and validate it exists
            _logger.LogDebug("[REGISTER] Querying role: {Role}", roleName);
            var role = await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RoleName == roleName);

            if (role == null)
            {
                _logger.LogError("[REGISTER] Role {Role} not found in database", roleName);
                return (false, $"Role '{roleName}' does not exist. Valid roles are: Student, Lecturer, Librarian, Admin");
            }

            _logger.LogDebug("[REGISTER] Role found: {Role} (ID: {RoleID})", roleName, role.RoleID);

            // Step 4: Map role to UserType
            var userType = roleName switch
            {
                "Student" => "Student",
                "Lecturer" => "Lecturer",
                "Librarian" => "Librarian",
                "Admin" => "Admin",
                _ => null
            };

            if (string.IsNullOrEmpty(userType))
            {
                _logger.LogError("[REGISTER] Unknown role {Role} for UserType mapping", roleName);
                return (false, "Invalid role type");
            }

            // Step 5: Validate email format if provided
            if (!string.IsNullOrWhiteSpace(email))
            {
                if (!IsValidEmail(email))
                {
                    _logger.LogWarning("[REGISTER] Invalid email format: {Email}", email);
                    return (false, $"Invalid email address format: '{email}'");
                }

                // Check for duplicate email
                var existingEmail = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == email);
                if (existingEmail != null)
                {
                    _logger.LogWarning("[REGISTER] Email {Email} already exists", email);
                    return (false, $"Email '{email}' is already registered");
                }
            }

            // Step 6: Hash password with BCrypt
            _logger.LogDebug("[REGISTER] Hashing password for {Username}", username);
            string hashedPassword;
            try
            {
                hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
                _logger.LogDebug("[REGISTER] Password hashed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[REGISTER] Failed to hash password for {Username}", username);
                return (false, "An error occurred while processing the password");
            }

            // Step 7: Create Account entity
            _logger.LogDebug("[REGISTER] Creating Account entity for {Username}", username);
            var account = new Account
            {
                Username = username,
                PasswordHash = hashedPassword,
                RoleID = role.RoleID,
                Status = "Active",
                CreatedDate = DateTime.UtcNow
            };

            // Step 8: Create User entity
            _logger.LogDebug("[REGISTER] Creating User entity for {Username}", username);
            var user = new User
            {
                Username = username,
                FullName = fullName,
                Email = email,
                Phone = phone,
                UserType = userType
            };

            // Step 9: Add entities to context
            _logger.LogDebug("[REGISTER] Adding Account and User to DbContext");
            _context.Accounts.Add(account);
            _context.Users.Add(user);

            // Step 10: Save changes to database
            _logger.LogDebug("[REGISTER] Saving changes to database");
            await _context.SaveChangesAsync();

            _logger.LogInformation("[REGISTER] Registration successful for {Username}. Account ID: {AccountID}, User ID: {UserID}", 
                username, account.AccountID, user.UserID);
            return (true, "");
        }
        catch (DbUpdateException dbEx)
        {
            _logger.LogError(dbEx, "[REGISTER] Database update error during registration for {Username}. Inner Exception: {InnerMessage}", 
                username, dbEx.InnerException?.Message);

            // Parse specific constraint violation messages
            var dbMessage = dbEx.InnerException?.Message ?? dbEx.Message;
            if (dbMessage.Contains("UNIQUE constraint", StringComparison.OrdinalIgnoreCase) ||
                dbMessage.Contains("unique", StringComparison.OrdinalIgnoreCase))
            {
                if (dbMessage.Contains("Username", StringComparison.OrdinalIgnoreCase))
                    return (false, "Username already exists in the system");
                if (dbMessage.Contains("Email", StringComparison.OrdinalIgnoreCase))
                    return (false, "Email already exists in the system");
            }

            if (dbMessage.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase))
            {
                return (false, $"Role '{roleName}' is not properly configured in the database");
            }

            return (false, $"Database error: {dbMessage}");
        }
        catch (InvalidOperationException invEx)
        {
            _logger.LogError(invEx, "[REGISTER] Invalid operation during registration for {Username}", username);
            return (false, "An invalid operation occurred. Please contact the administrator.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[REGISTER] Unexpected error during registration for {Username}. Exception Type: {ExceptionType}", 
                username, ex.GetType().Name);
            return (false, $"An unexpected error occurred: {ex.Message}");
        }
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    public async Task<Account?> GetAccountByUsernameAsync(string username)
    {
        try
        {
            _logger.LogDebug("[AUTH] Fetching account with role for username: {Username}", username);
            return await _context.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Username == username);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[AUTH] Error fetching account for {Username}", username);
            return null;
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

    public async Task<RefreshToken?> SaveRefreshTokenAsync(int accountId, string token, DateTime expiryDate)
    {
        try
        {
            _logger.LogDebug("[REFRESH_TOKEN] Saving refresh token for AccountID: {AccountID}", accountId);
            
            var refreshToken = new RefreshToken
            {
                AccountID = accountId,
                Token = token,
                ExpiryDate = expiryDate,
                CreatedDate = DateTime.UtcNow
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            _logger.LogInformation("[REFRESH_TOKEN] Refresh token saved successfully for AccountID: {AccountID}", accountId);
            return refreshToken;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[REFRESH_TOKEN] Error saving refresh token for AccountID: {AccountID}", accountId);
            return null;
        }
    }

    public async Task<RefreshToken?> GetValidRefreshTokenAsync(string token)
    {
        try
        {
            _logger.LogDebug("[REFRESH_TOKEN] Retrieving refresh token");
            var refreshToken = await _context.RefreshTokens
                .Include(rt => rt.Account)
                .FirstOrDefaultAsync(rt => rt.Token == token);

            if (refreshToken == null)
            {
                _logger.LogWarning("[REFRESH_TOKEN] Refresh token not found");
                return null;
            }

            if (!refreshToken.IsValid)
            {
                _logger.LogWarning("[REFRESH_TOKEN] Refresh token is invalid (expired or revoked)");
                return null;
            }

            _logger.LogInformation("[REFRESH_TOKEN] Valid refresh token retrieved for AccountID: {AccountID}", refreshToken.AccountID);
            return refreshToken;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[REFRESH_TOKEN] Error retrieving refresh token");
            return null;
        }
    }

    public async Task<bool> RevokeRefreshTokenAsync(string token)
    {
        try
        {
            _logger.LogDebug("[REFRESH_TOKEN] Revoking refresh token");
            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == token);

            if (refreshToken == null)
            {
                _logger.LogWarning("[REFRESH_TOKEN] Refresh token not found for revocation");
                return false;
            }

            refreshToken.RevokedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("[REFRESH_TOKEN] Refresh token revoked successfully");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[REFRESH_TOKEN] Error revoking refresh token");
            return false;
        }
    }

    public async Task<bool> RevokeAllUserRefreshTokensAsync(int accountId)
    {
        try
        {
            _logger.LogDebug("[REFRESH_TOKEN] Revoking all refresh tokens for AccountID: {AccountID}", accountId);
            var tokens = await _context.RefreshTokens
                .Where(rt => rt.AccountID == accountId && rt.RevokedDate == null)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.RevokedDate = DateTime.UtcNow;
            }

            if (tokens.Count > 0)
            {
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("[REFRESH_TOKEN] All refresh tokens revoked for AccountID: {AccountID}", accountId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[REFRESH_TOKEN] Error revoking all refresh tokens for AccountID: {AccountID}", accountId);
            return false;
        }
    }
}

