using Microsoft.EntityFrameworkCore;
using LibraryManagement.API.Models;
using LibraryManagement.API.DTOs;

namespace LibraryManagement.API.Data.Repositories;

public class RequestRepository
{
    private readonly LibraryManagementDbContext _context;
    private readonly ILogger<RequestRepository> _logger;

    public RequestRepository(LibraryManagementDbContext context, ILogger<RequestRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(bool Success, int RequestId, string ErrorMessage)> SubmitRequestAsync(
        int senderId, int? bookId, string requestType, string? description,
        string? requestedTitle, string? requestedAuthor, string? requestedCategory,
        int? requestedQuantity)
    {
        try
        {
            // Verify user exists
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserID == senderId);
            if (user == null)
                return (false, 0, "Người dùng không tồn tại");

            // Validate based on request type
            if (requestType == "Muon")
            {
                if (bookId == null)
                    return (false, 0, "Yêu cầu mượn sách phải chỉ định BookID");

                if (requestedQuantity == null || requestedQuantity <= 0)
                    return (false, 0, "Số lượng mượn phải lớn hơn 0");

                var book = await _context.Books.FirstOrDefaultAsync(b => b.BookID == bookId);
                if (book == null)
                    return (false, 0, "Không tìm thấy sách");

                if (book.AvailableQuantity < requestedQuantity)
                    return (false, 0, "Sách không đủ số lượng để mượn");
            }
            else if (requestType == "Tra")
            {
                if (bookId == null)
                    return (false, 0, "Yêu cầu trả sách phải chỉ định BookID");

                if (requestedQuantity == null || requestedQuantity <= 0)
                    return (false, 0, "Số lượng trả phải lớn hơn 0");
            }
            else if (requestType == "ThemSachMoi")
            {
                if (string.IsNullOrWhiteSpace(requestedTitle))
                    return (false, 0, "Yêu cầu thêm sách mới phải có tên sách");

                if (string.IsNullOrWhiteSpace(requestedAuthor))
                    return (false, 0, "Yêu cầu thêm sách mới phải có tác giả");

                if (requestedQuantity == null || requestedQuantity <= 0)
                    return (false, 0, "Số lượng phải lớn hơn 0");
            }
            else if (requestType == "TaiBan")
            {
                if (string.IsNullOrWhiteSpace(requestedTitle))
                    return (false, 0, "Yêu cầu tái bản phải có tên sách");

                if (requestedQuantity == null || requestedQuantity <= 0)
                    return (false, 0, "Số lượng tái bản phải lớn hơn 0");
            }
            else if (requestType == "GiaHan")
            {
                if (bookId == null)
                    return (false, 0, "Yêu cầu gia hạn phải chỉ định BookID");

                // Check if user has an active borrow for this book
                var activeBorrow = await _context.Requests
                    .FirstOrDefaultAsync(r => r.SenderID == senderId && r.BookID == bookId
                        && r.RequestType == "Muon" && r.Status == 1
                        && !_context.Requests.Any(r2 => r2.SenderID == senderId && r2.BookID == bookId
                            && r2.RequestType == "Tra" && r2.Status >= 0 && r2.RequestDate > r.RequestDate));

                if (activeBorrow == null)
                    return (false, 0, "Bạn không có sách này đang mượn để gia hạn");
            }

            var request = new Request
            {
                SenderID = senderId,
                BookID = bookId,
                RequestType = requestType,
                Description = description,
                RequestedTitle = requestedTitle,
                RequestedAuthor = requestedAuthor,
                RequestedCategory = requestedCategory,
                RequestedQuantity = requestedQuantity,
                RequestDate = DateTime.Now,
                Status = 0
            };

            _context.Requests.Add(request);
            await _context.SaveChangesAsync();

            return (true, request.RequestID, "");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting request");
            return (false, 0, "Lỗi gửi yêu cầu. Vui lòng thử lại.");
        }
    }

    public async Task<List<RequestDto>> GetUserRequestsAsync(int userId, int? statusFilter = null)
    {
        try
        {
            var query = _context.Requests
                .Include(r => r.Sender)
                .Include(r => r.Book)
                .Include(r => r.Approver)
                .Where(r => r.SenderID == userId);

            if (statusFilter != null)
                query = query.Where(r => r.Status == statusFilter);

            var requests = await query
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return requests.Select(r => MapToRequestDto(r)).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching requests for user {UserId}", userId);
            throw;
        }
    }

    public async Task<List<RequestDto>> GetPendingRequestsAsync(string? requestTypeFilter = null)
    {
        try
        {
            var query = _context.Requests
                .Include(r => r.Sender)
                .Include(r => r.Book)
                .Include(r => r.Approver)
                .Where(r => r.Status == 0);

            if (!string.IsNullOrEmpty(requestTypeFilter))
                query = query.Where(r => r.RequestType == requestTypeFilter);

            var requests = await query
                .OrderBy(r => r.RequestDate)
                .ToListAsync();

            return requests.Select(r => MapToRequestDto(r)).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching pending requests");
            throw;
        }
    }

    public async Task<RequestDto?> GetRequestByIdAsync(int requestId)
    {
        try
        {
            var request = await _context.Requests
                .Include(r => r.Sender)
                .Include(r => r.Book)
                .Include(r => r.Approver)
                .FirstOrDefaultAsync(r => r.RequestID == requestId);

            if (request == null)
                return null;

            return MapToRequestDto(request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching request {RequestId}", requestId);
            throw;
        }
    }

    private RequestDto MapToRequestDto(Request request)
    {
        var statusMap = request.Status switch
        {
            0 => "Chờ duyệt",
            1 => "Đã duyệt",
            2 => "Từ chối",
            _ => "Không xác định"
        };

        var daysRemaining = default(int?);
        var overdueDays = default(int?);

        if (request.RequestType == "Muon" && request.Status == 1 && request.DueDate.HasValue)
        {
            var daysUntilDue = (request.DueDate.Value.Date - DateTime.Now.Date).Days;
            if (daysUntilDue >= 0)
                daysRemaining = daysUntilDue;
            else
                overdueDays = Math.Abs(daysUntilDue);
        }

        return new RequestDto
        {
            RequestID = request.RequestID,
            SenderID = request.SenderID,
            SenderName = request.Sender?.FullName ?? "Không xác định",
            BookID = request.BookID,
            BookTitle = request.Book?.Title ?? request.RequestedTitle ?? "N/A",
            BookAuthor = request.Book?.Author ?? request.RequestedAuthor ?? "N/A",
            BookCategory = request.Book?.Category ?? request.RequestedCategory,
            RequestType = request.RequestType,
            Description = request.Description,
            RequestedTitle = request.RequestedTitle,
            RequestedAuthor = request.RequestedAuthor,
            RequestedCategory = request.RequestedCategory,
            RequestedQuantity = request.RequestedQuantity,
            RequestDate = request.RequestDate,
            Status = statusMap,
            StatusCode = request.Status,
            ApproverName = request.Approver?.FullName,
            ApprovalDate = request.ApprovalDate,
            DueDate = request.DueDate,
            ReturnDate = request.ReturnDate,
            DaysRemaining = daysRemaining,
            OverdueDays = overdueDays
        };
    }
}
