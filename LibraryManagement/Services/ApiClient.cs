using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using LibraryManagement.Models;

namespace LibraryManagement.Services;

/// <summary>
/// HTTP client service for communicating with the Azure LibraryManagement API.
/// API URL: https://library-mgmt-egc9fjebaydtfkby.southeastasia-01.azurewebsites.net
/// </summary>
public class ApiClient
{
    private static readonly HttpClient _httpClient = CreateHttpClient();
    private readonly ILogger _logger;
    private readonly DiagnosticLogger _diagnosticLogger;

    private static HttpClient CreateHttpClient()
    {
        var handler = new HttpClientHandler();
        if (AppConfig.ApiBaseUrl.Contains("localhost"))
        {
            handler.ServerCertificateCustomValidationCallback = (_, _, _, _) => true;
        }

        var client = new HttpClient(handler);

        // Normalize Base URL to avoid accidental double slashes when combining
        // with request paths (e.g. "/api/..."), and ensure a single trailing slash.
        var rawBase = AppConfig.ApiBaseUrl ?? string.Empty;
        var normalized = rawBase.Trim();
        if (!normalized.EndsWith("/")) normalized += "/";
        client.BaseAddress = new Uri(normalized);
        client.Timeout = TimeSpan.FromSeconds(AppConfig.ApiTimeout);

        // Diagnostic: log the effective base address to help diagnose double-slash issues
        try { Console.WriteLine($"[API CLIENT] BaseAddress set to: {client.BaseAddress}"); } catch { }

        client.DefaultRequestHeaders.Add("User-Agent", "LibraryManagement-WinForms/1.0");
        return client;
    }

    public ApiClient(ILogger? logger = null)
    {
        _logger = logger ?? new ConsoleLogger();
        _diagnosticLogger = new DiagnosticLogger("LibraryManagement.log");
        ValidateApiConfiguration();
        
        // ✅ CRITICAL FIX: Automatically set token from AppConfig if available
        if (!string.IsNullOrEmpty(AppConfig.JwtToken))
        {
            SetAuthorizationToken(AppConfig.JwtToken);
            _diagnosticLogger.Log($"[API_CLIENT] ✓ Token loaded from AppConfig: {AppConfig.JwtToken.Substring(0, 20)}...");
        }
        else
        {
            _diagnosticLogger.Log($"[API_CLIENT] ⚠️  No token in AppConfig (user may not be authenticated)");
        }
    }

    private void ValidateApiConfiguration()
    {
        try
        {
            var baseUrl = AppConfig.ApiBaseUrl;
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new InvalidOperationException("API Base URL is not configured");
            }

            if (!baseUrl.StartsWith("https://") && !baseUrl.StartsWith("http://localhost"))
            {
                throw new InvalidOperationException($"API URL must use HTTPS. Current: {baseUrl}");
            }

            _diagnosticLogger.Log($"\n{'='*70}");
            _diagnosticLogger.Log($"✓ API CONFIGURATION VALID");
            _diagnosticLogger.Log($"  - URL: {baseUrl}");
            _diagnosticLogger.Log($"  - Timeout: {AppConfig.ApiTimeout}s");
            _diagnosticLogger.Log($"{'='*70}\n");
        }
        catch (Exception ex)
        {
            _diagnosticLogger.LogError($"❌ API Configuration ERROR: {ex.Message}", ex);
            _logger.LogError($"API Config Error: {ex.Message}", ex);
            throw;
        }
    }

    public void SetAuthorizationToken(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    public void ClearAuthorizationToken()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(string username, string password)
    {
        try
        {
            var request = new { username, password };
            var response = await _httpClient.PostAsJsonAsync("/api/auth/login", request);
            return await HandleResponse<LoginResponse>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("Login failed", ex);
            return new ApiResponse<LoginResponse> { Success = false, Message = $"Login error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<object>> RegisterAsync(
        string username, string password, string fullName, string? email, string? phone, string roleName)
    {
        try
        {
            _diagnosticLogger.Log($"[REGISTER_API_CLIENT] Preparing registration request for: {username}");
            _diagnosticLogger.Log($"[REGISTER_API_CLIENT] Role: {roleName}, Email: {email}");

            var request = new { username, password, fullName, email, phone, roleName };
            var response = await _httpClient.PostAsJsonAsync("/api/auth/register", request);

            _diagnosticLogger.Log($"[REGISTER_API_CLIENT] Response status: {response.StatusCode}");
            return await HandleResponse<object>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("Registration failed", ex);
            _diagnosticLogger.LogError($"[REGISTER_API_CLIENT] Registration error", ex);
            return new ApiResponse<object> { Success = false, Message = $"Registration error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<List<BookDto>>> GetBooksAsync(bool onlyAvailable = false)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/books?onlyAvailable={onlyAvailable}");
            return await HandleResponse<List<BookDto>>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("GetBooks failed", ex);
            return new ApiResponse<List<BookDto>> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<List<BookStatisticsDto>>> GetBookStatisticsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/books/statistics");
            return await HandleResponse<List<BookStatisticsDto>>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("GetBookStatistics failed", ex);
            return new ApiResponse<List<BookStatisticsDto>> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<BookDto>> AddBookAsync(string title, string author, string category, int totalQuantity)
    {
        try
        {
            var request = new { title, author, category, totalQuantity };
            var response = await _httpClient.PostAsJsonAsync("/api/books", request);
            return await HandleResponse<BookDto>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("AddBook failed", ex);
            return new ApiResponse<BookDto> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<object>> UpdateBookAsync(int bookId, string title, string author, string category, int totalQuantity)
    {
        try
        {
            var request = new { title, author, category, totalQuantity };
            var response = await _httpClient.PutAsJsonAsync($"/api/books/{bookId}", request);
            return await HandleResponse<object>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("UpdateBook failed", ex);
            return new ApiResponse<object> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<int>> SubmitRequestAsync(int? bookId, string requestType, string? description,
        string? requestedTitle, string? requestedAuthor, string? requestedCategory, int? requestedQuantity)
    {
        try
        {
            var request = new { bookId, requestType, description, requestedTitle, requestedAuthor, requestedCategory, requestedQuantity };
            var response = await _httpClient.PostAsJsonAsync("/api/requests", request);
            return await HandleResponse<int>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("SubmitRequest failed", ex);
            return new ApiResponse<int> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<List<RequestDto>>> GetMyRequestsAsync(int? status = null)
    {
        try
        {
            var url = status.HasValue ? $"/api/requests/my?status={status}" : "/api/requests/my";
            var response = await _httpClient.GetAsync(url);
            return await HandleResponse<List<RequestDto>>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("GetMyRequests failed", ex);
            return new ApiResponse<List<RequestDto>> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<List<RequestDto>>> GetPendingRequestsAsync(string? requestType = null)
    {
        try
        {
            var url = !string.IsNullOrEmpty(requestType) ? $"/api/requests/pending?requestType={requestType}" : "/api/requests/pending";
            var response = await _httpClient.GetAsync(url);
            return await HandleResponse<List<RequestDto>>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("GetPendingRequests failed", ex);
            return new ApiResponse<List<RequestDto>> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<object>> ApproveRequestAsync(int requestId)
    {
        try
        {
            var request = new { requestId };
            var response = await _httpClient.PutAsJsonAsync($"/api/requests/{requestId}/approve", request);
            return await HandleResponse<object>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"ApproveRequest failed", ex);
            return new ApiResponse<object> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<object>> RejectRequestAsync(int requestId, string? rejectReason = null)
    {
        try
        {
            var request = new { requestId, rejectReason };
            var response = await _httpClient.PutAsJsonAsync($"/api/requests/{requestId}/reject", request);
            return await HandleResponse<object>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"RejectRequest failed", ex);
            return new ApiResponse<object> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    // ADMIN ENDPOINTS
    public async Task<ApiResponse<DashboardStatisticsDto>> GetDashboardStatisticsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/admin/statistics");
            return await HandleResponse<DashboardStatisticsDto>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("GetDashboardStatistics failed", ex);
            return new ApiResponse<DashboardStatisticsDto> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<List<AdminUserDto>>> GetAllUsersAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/admin/users");
            return await HandleResponse<List<AdminUserDto>>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("GetAllUsers failed", ex);
            return new ApiResponse<List<AdminUserDto>> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<List<AdminUserDto>>> GetUsersByTypeAsync(string userType)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/admin/users/by-type/{userType}");
            return await HandleResponse<List<AdminUserDto>>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"GetUsersByType failed", ex);
            return new ApiResponse<List<AdminUserDto>> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<AdminUserDto>> GetUserByIdAsync(int userId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/admin/users/{userId}");
            return await HandleResponse<AdminUserDto>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"GetUserById failed", ex);
            return new ApiResponse<AdminUserDto> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<object>> DeleteUserAsync(int userId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/admin/users/{userId}");
            return await HandleResponse<object>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"DeleteUser failed", ex);
            return new ApiResponse<object> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<object>> ResetUserPasswordAsync(int userId, string newPassword)
    {
        try
        {
            var request = new { userID = userId, newPassword };
            var response = await _httpClient.PutAsJsonAsync($"/api/admin/users/{userId}/password", request);
            return await HandleResponse<object>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"ResetUserPassword failed", ex);
            return new ApiResponse<object> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<object>> UpdateUserAsync(int userId, UpdateUserDto updateDto)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/admin/users/{userId}", updateDto);
            return await HandleResponse<object>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"UpdateUser failed", ex);
            return new ApiResponse<object> { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<RefreshTokenResponse>> RefreshTokenAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(AppConfig.JwtToken) || string.IsNullOrWhiteSpace(AppConfig.RefreshToken))
            {
                _logger.LogWarning("Cannot refresh token: JWT or Refresh token is missing");
                return new ApiResponse<RefreshTokenResponse> 
                { 
                    Success = false, 
                    Message = "Refresh token không khả dụng. Vui lòng đăng nhập lại." 
                };
            }

            _logger.LogInformation("[TOKEN_REFRESH] Attempting to refresh token");
            _diagnosticLogger.Log($"[TOKEN_REFRESH] Current JWT length: {AppConfig.JwtToken?.Length ?? 0}");
            _diagnosticLogger.Log($"[TOKEN_REFRESH] Current Refresh token length: {AppConfig.RefreshToken?.Length ?? 0}");

            var request = new 
            { 
                token = AppConfig.JwtToken, 
                refreshToken = AppConfig.RefreshToken 
            };

            var response = await _httpClient.PostAsJsonAsync("/api/auth/refresh", request);
            var result = await HandleResponse<RefreshTokenResponse>(response);

            if (result.Success && result.Data != null)
            {
                _logger.LogInformation("[TOKEN_REFRESH] Token refresh successful");
                _diagnosticLogger.Log($"[TOKEN_REFRESH] New token generated");

                // Update stored tokens
                AppConfig.JwtToken = result.Data.Token;
                AppConfig.RefreshToken = result.Data.RefreshToken;

                // Update authorization header
                if (!string.IsNullOrWhiteSpace(result.Data.Token))
                {
                    SetAuthorizationToken(result.Data.Token);
                }

                return result;
            }

            _logger.LogWarning($"[TOKEN_REFRESH] Token refresh failed: {result.Message}");
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError("[TOKEN_REFRESH] Token refresh error", ex);
            _diagnosticLogger.LogError("[TOKEN_REFRESH] Exception during refresh", ex);
            return new ApiResponse<RefreshTokenResponse> 
            { 
                Success = false, 
                Message = $"Token refresh error: {ex.Message}" 
            };
        }
    }

    public async Task<bool> EnsureTokenValidAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(AppConfig.JwtToken))
            {
                _logger.LogWarning("[TOKEN_VALIDATION] No JWT token available");
                return false;
            }

            // Check if we can decode the token and check expiry
            if (!IsTokenExpiringSoon(AppConfig.JwtToken))
            {
                _diagnosticLogger.Log($"[TOKEN_VALIDATION] Token is still valid");
                return true;
            }

            _logger.LogInformation("[TOKEN_VALIDATION] Token expiring soon, attempting refresh");

            if (string.IsNullOrWhiteSpace(AppConfig.RefreshToken))
            {
                _logger.LogWarning("[TOKEN_VALIDATION] Refresh token not available");
                AppConfig.ClearAuthentication();
                return false;
            }

            // Attempt to refresh the token
            var refreshResult = await RefreshTokenAsync();

            if (!refreshResult.Success)
            {
                _logger.LogWarning("[TOKEN_VALIDATION] Token refresh failed, clearing authentication");
                AppConfig.ClearAuthentication();
                return false;
            }

            _logger.LogInformation("[TOKEN_VALIDATION] Token successfully refreshed");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError("[TOKEN_VALIDATION] Error validating/refreshing token", ex);
            AppConfig.ClearAuthentication();
            return false;
        }
    }

    private bool IsTokenExpiringSoon(string token)
    {
        try
        {
            // Simple check: decode the JWT and check if expiry is within 5 minutes
            var parts = token.Split('.');
            if (parts.Length != 3) return true; // Invalid token

            var payload = parts[1];
            // Add padding if needed
            while (payload.Length % 4 != 0)
                payload += "=";

            var jsonBytes = Convert.FromBase64String(payload);
            var json = System.Text.Encoding.UTF8.GetString(jsonBytes);
            
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                var root = doc.RootElement;
                if (root.TryGetProperty("exp", out var expProp) && expProp.TryGetInt64(out var expValue))
                {
                    var expiryTime = UnixTimeStampToDateTime(expValue);
                    var thresholdTime = DateTime.UtcNow.AddMinutes(5); // Refresh if expiring within 5 minutes
                    
                    _diagnosticLogger.Log($"[TOKEN_EXPIRY] Expiry time: {expiryTime:O}, Threshold: {thresholdTime:O}");
                    return expiryTime <= thresholdTime;
                }
            }

            return true; // If we can't determine expiry, treat as expiring
        }
        catch (Exception ex)
        {
            _logger.LogError("[TOKEN_EXPIRY] Error checking token expiry", ex);
            return true; // If we can't check, treat as expiring
        }
    }

    private DateTime UnixTimeStampToDateTime(long unixTimeStamp)
    {
        var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddSeconds(unixTimeStamp).ToUniversalTime();
        return dateTime;
    }

    private async Task<ApiResponse<T>> HandleResponse<T>(HttpResponseMessage response)
    {
        try
        {
            var content = await response.Content.ReadAsStringAsync();

            _diagnosticLogger.Log($"[RESPONSE_HANDLER] Status: {response.StatusCode}");
            _diagnosticLogger.Log($"[RESPONSE_HANDLER] Content-Type: {response.Content.Headers.ContentType}");
            _diagnosticLogger.Log($"[RESPONSE_HANDLER] Content: {(content.Length > 200 ? content.Substring(0, 200) + "..." : content)}");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                _diagnosticLogger.LogError($"[RESPONSE_HANDLER] ❌ 401 UNAUTHORIZED - Session expired or token invalid", null);
                _diagnosticLogger.Log($"[RESPONSE_HANDLER] Current token: {(string.IsNullOrEmpty(AppConfig.JwtToken) ? "NULL" : AppConfig.JwtToken.Substring(0, 20) + "...")}");
                AppConfig.ClearAuthentication();
                return new ApiResponse<T> 
                { 
                    Success = false, 
                    Message = "Phiên làm việc hết hạn. Vui lòng đăng nhập lại." 
                };
            }

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var errorResponse = JsonSerializer.Deserialize<ApiResponse<T>>(content);
                    if (errorResponse != null)
                    {
                        _diagnosticLogger.Log($"[RESPONSE_HANDLER] Error response parsed: {errorResponse.Message}");
                        return errorResponse;
                    }
                }
                catch (Exception parseEx)
                {
                    _diagnosticLogger.LogError($"[RESPONSE_HANDLER] Failed to parse error response", parseEx);
                }
                return new ApiResponse<T> { Success = false, Message = $"Lỗi máy chủ ({(int)response.StatusCode}): {content}" };
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<ApiResponse<T>>(content, options);
            if (result == null)
            {
                _diagnosticLogger.Log($"[RESPONSE_HANDLER] Deserialization returned null");
                return new ApiResponse<T> { Success = false, Message = "Không thể phân tích phản hồi" };
            }

            _diagnosticLogger.Log($"[RESPONSE_HANDLER] Success - Message: {result.Message}");
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError("HandleResponse error", ex);
            _diagnosticLogger.LogError($"[RESPONSE_HANDLER] Exception", ex);
            throw;
        }
    }

    public void Dispose() => _diagnosticLogger?.Dispose();
}

// ==================== DIAGNOSTIC LOGGER ====================
public class DiagnosticLogger : IDisposable
{
    private readonly string _logFilePath;
    private readonly object _lockObject = new object();

    public string LogFilePath => _logFilePath;

    public DiagnosticLogger(string filename)
    {
        try
        {
            var appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LibraryManagement");
            if (!Directory.Exists(appDataPath)) Directory.CreateDirectory(appDataPath);
            _logFilePath = Path.Combine(appDataPath, filename);
        }
        catch
        {
            _logFilePath = filename;
        }
    }

    public void Log(string message)
    {
        lock (_lockObject)
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                File.AppendAllText(_logFilePath, $"[{timestamp}] {message}\n");
                Console.WriteLine($"[{timestamp}] {message}");
            }
            catch { }
        }
    }

    public void LogError(string message, Exception? ex)
    {
        lock (_lockObject)
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                var logMsg = $"[{timestamp}] ERROR: {message}";
                if (ex != null) logMsg += $"\n{ex}";
                File.AppendAllText(_logFilePath, logMsg + "\n" + new string('=', 80) + "\n");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(logMsg);
                Console.ResetColor();
            }
            catch { }
        }
    }

    public void Dispose() { }
}

// ==================== DTOs ====================
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}

public class LoginResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public string? RefreshToken { get; set; }
    public UserDto? User { get; set; }
}

public class UserDto
{
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? UserType { get; set; }
    public string? RoleName { get; set; }
}

public class BookDto
{
    public int BookID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
}

public class BookStatisticsDto
{
    public int BookID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public int BorrowedQuantity { get; set; }
    public int PendingBorrowRequests { get; set; }
    public decimal UsagePercentage { get; set; }
}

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
    public int? RequestedQuantity { get; set; }
    public DateTime RequestDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string? ApproverName { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int? DaysRemaining { get; set; }
    public int? OverdueDays { get; set; }
}

public class AdminUserDto
{
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? UserType { get; set; }
    public string? RoleName { get; set; }
}

public class DashboardStatisticsDto
{
    public int TotalBooks { get; set; }
    public int TotalUsers { get; set; }
    public int BorrowedBooks { get; set; }
    public int PendingRequests { get; set; }
}

public class UpdateUserDto
{
    public int UserID { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? UserType { get; set; }
}

// ==================== Logger ====================
public interface ILogger
{
    void LogError(string message, Exception? ex = null);
    void LogInformation(string message);
    void LogWarning(string message);
}

public class ConsoleLogger : ILogger
{
    public void LogError(string message, Exception? ex = null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] {message}");
        Console.ResetColor();
    }

    public void LogInformation(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"[INFO] {message}");
        Console.ResetColor();
    }

    public void LogWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[WARNING] {message}");
        Console.ResetColor();
    }
}
