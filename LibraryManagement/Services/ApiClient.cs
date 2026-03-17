using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace LibraryManagement.Services;

/// <summary>
/// HTTP client service for communicating with the LibraryManagement API.
/// Handles JWT authentication, error handling, and request/response serialization.
/// </summary>
public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;

    public ApiClient(ILogger? logger = null)
    {
        var handler = new HttpClientHandler();
        
        // For development: accept self-signed certificates
        if (AppConfig.ApiBaseUrl.Contains("localhost"))
        {
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
        }

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(AppConfig.ApiBaseUrl),
            Timeout = TimeSpan.FromSeconds(AppConfig.ApiTimeout)
        };

        _logger = logger ?? new ConsoleLogger();
    }

    /// <summary>
    /// Set JWT authentication token for subsequent requests
    /// </summary>
    public void SetAuthorizationToken(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    /// <summary>
    /// Clear authentication token
    /// </summary>
    public void ClearAuthorizationToken()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    /// <summary>
    /// POST login request
    /// </summary>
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
            return new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = $"Lỗi đăng nhập: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// POST register request
    /// </summary>
    public async Task<ApiResponse<object>> RegisterAsync(
        string username, string password, string fullName, 
        string? email, string? phone, string roleName)
    {
        try
        {
            var request = new { username, password, fullName, email, phone, roleName };
            var response = await _httpClient.PostAsJsonAsync("/api/auth/register", request);
            return await HandleResponse<object>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("Registration failed", ex);
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Lỗi đăng ký: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// GET all books
    /// </summary>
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
            return new ApiResponse<List<BookDto>>
            {
                Success = false,
                Message = $"Lỗi tải danh sách sách: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// GET single book by ID
    /// </summary>
    public async Task<ApiResponse<BookDto>> GetBookByIdAsync(int bookId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/books/{bookId}");
            return await HandleResponse<BookDto>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"GetBookById {bookId} failed", ex);
            return new ApiResponse<BookDto>
            {
                Success = false,
                Message = $"Lỗi tải sách: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// POST new book (Librarian only)
    /// </summary>
    public async Task<ApiResponse<BookDto>> AddBookAsync(
        string title, string author, string? category, int quantity)
    {
        try
        {
            var request = new { title, author, category, quantity };
            var response = await _httpClient.PostAsJsonAsync("/api/books", request);
            return await HandleResponse<BookDto>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("AddBook failed", ex);
            return new ApiResponse<BookDto>
            {
                Success = false,
                Message = $"Lỗi thêm sách: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// PUT update book stock
    /// </summary>
    public async Task<ApiResponse<object>> UpdateBookStockAsync(int bookId, int quantityChange)
    {
        try
        {
            var request = new { bookId, quantityChange };
            var response = await _httpClient.PutAsJsonAsync($"/api/books/{bookId}/stock", request);
            return await HandleResponse<object>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"UpdateBookStock {bookId} failed", ex);
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Lỗi cập nhật kho: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// GET book statistics (Librarian/Admin only)
    /// </summary>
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
            return new ApiResponse<List<BookStatisticsDto>>
            {
                Success = false,
                Message = $"Lỗi tải thống kê: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// POST submit request
    /// </summary>
    public async Task<ApiResponse<int>> SubmitRequestAsync(
        int? bookId, string requestType, string? description,
        string? requestedTitle, string? requestedAuthor, string? requestedCategory,
        int? requestedQuantity)
    {
        try
        {
            var request = new
            {
                bookId,
                requestType,
                description,
                requestedTitle,
                requestedAuthor,
                requestedCategory,
                requestedQuantity
            };
            var response = await _httpClient.PostAsJsonAsync("/api/requests", request);
            return await HandleResponse<int>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("SubmitRequest failed", ex);
            return new ApiResponse<int>
            {
                Success = false,
                Message = $"Lỗi gửi yêu cầu: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// GET user's requests
    /// </summary>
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
            return new ApiResponse<List<RequestDto>>
            {
                Success = false,
                Message = $"Lỗi tải yêu cầu: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// GET pending requests (Librarian/Admin only)
    /// </summary>
    public async Task<ApiResponse<List<RequestDto>>> GetPendingRequestsAsync(string? requestType = null)
    {
        try
        {
            var url = !string.IsNullOrEmpty(requestType) 
                ? $"/api/requests/pending?requestType={requestType}" 
                : "/api/requests/pending";
            var response = await _httpClient.GetAsync(url);
            return await HandleResponse<List<RequestDto>>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("GetPendingRequests failed", ex);
            return new ApiResponse<List<RequestDto>>
            {
                Success = false,
                Message = $"Lỗi tải yêu cầu: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// GET single request by ID
    /// </summary>
    public async Task<ApiResponse<RequestDto>> GetRequestByIdAsync(int requestId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/requests/{requestId}");
            return await HandleResponse<RequestDto>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"GetRequestById {requestId} failed", ex);
            return new ApiResponse<RequestDto>
            {
                Success = false,
                Message = $"Lỗi tải yêu cầu: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// PUT approve request
    /// </summary>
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
            _logger.LogError($"ApproveRequest {requestId} failed", ex);
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Lỗi duyệt yêu cầu: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// PUT reject request
    /// </summary>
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
            _logger.LogError($"RejectRequest {requestId} failed", ex);
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Lỗi từ chối yêu cầu: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Handle HTTP response and deserialize JSON
    /// </summary>
    private async Task<ApiResponse<T>> HandleResponse<T>(HttpResponseMessage response)
    {
        try
        {
            var content = await response.Content.ReadAsStringAsync();

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                AppConfig.ClearAuthentication();
                return new ApiResponse<T>
                {
                    Success = false,
                    Message = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại."
                };
            }

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var errorResponse = JsonSerializer.Deserialize<ApiResponse<T>>(content);
                    if (errorResponse != null)
                        return errorResponse;
                }
                catch { }

                return new ApiResponse<T>
                {
                    Success = false,
                    Message = $"Lỗi server ({(int)response.StatusCode}): {content}"
                };
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<ApiResponse<T>>(content, options);
            return result ?? new ApiResponse<T> { Success = false, Message = "Không thể xử lý phản hồi" };
        }
        catch (Exception ex)
        {
            _logger.LogError("HandleResponse error", ex);
            throw;
        }
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }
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

// ==================== Simple Logger ====================

public interface ILogger
{
    void LogError(string message, Exception? ex = null);
    void LogInfo(string message);
}

public class ConsoleLogger : ILogger
{
    public void LogError(string message, Exception? ex = null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] {message}");
        if (ex != null)
            Console.WriteLine($"Details: {ex}");
        Console.ResetColor();
    }

    public void LogInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[INFO] {message}");
        Console.ResetColor();
    }
}
