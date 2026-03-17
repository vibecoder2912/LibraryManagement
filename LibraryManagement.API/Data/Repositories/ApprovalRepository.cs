using Microsoft.EntityFrameworkCore;
using LibraryManagement.API.Models;

namespace LibraryManagement.API.Data.Repositories;

public class ApprovalRepository
{
    private readonly LibraryManagementDbContext _context;
    private readonly ILogger<ApprovalRepository> _logger;

    public ApprovalRepository(LibraryManagementDbContext context, ILogger<ApprovalRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(bool Success, string ErrorMessage)> ApproveBorrowAsync(int requestId, int approverId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var request = await _context.Requests
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r => r.RequestID == requestId);

            if (request == null)
                return (false, "Không tìm thấy yêu cầu");

            if (request.RequestType != "Muon")
                return (false, "Yêu cầu này không phải là yêu cầu mượn sách");

            if (request.Status != 0)
                return (false, "Yêu cầu này đã được xử lý trước đó");

            if (request.Book == null)
                return (false, "Không tìm thấy sách");

            var requestedQuantity = request.RequestedQuantity ?? 1;
            if (request.Book.AvailableQuantity < requestedQuantity)
                return (false, "Sách không đủ số lượng");

            // Update request
            request.Status = 1;
            request.ApproverID = approverId;
            request.ApprovalDate = DateTime.Now;
            request.DueDate = DateTime.Now.AddDays(7);

            // Update book stock
            request.Book.AvailableQuantity -= requestedQuantity;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error approving borrow request {RequestId}", requestId);
            return (false, "Lỗi duyệt yêu cầu. Vui lòng thử lại.");
        }
    }

    public async Task<(bool Success, string ErrorMessage)> ApproveReturnAsync(int requestId, int approverId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var request = await _context.Requests
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r => r.RequestID == requestId);

            if (request == null)
                return (false, "Không tìm thấy yêu cầu");

            if (request.RequestType != "Tra")
                return (false, "Yêu cầu này không phải là yêu cầu trả sách");

            if (request.Status != 0)
                return (false, "Yêu cầu này đã được xử lý trước đó");

            if (request.Book == null)
                return (false, "Không tìm thấy sách");

            var requestedQuantity = request.RequestedQuantity ?? 1;

            // Update request
            request.Status = 1;
            request.ApproverID = approverId;
            request.ApprovalDate = DateTime.Now;
            request.ReturnDate = DateTime.Now;

            // Update book stock
            request.Book.AvailableQuantity += requestedQuantity;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error approving return request {RequestId}", requestId);
            return (false, "Lỗi duyệt yêu cầu. Vui lòng thử lại.");
        }
    }

    public async Task<(bool Success, string ErrorMessage)> ApproveGenericRequestAsync(
        int requestId, int approverId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var request = await _context.Requests
                .FirstOrDefaultAsync(r => r.RequestID == requestId);

            if (request == null)
                return (false, "Không tìm thấy yêu cấu");

            if (request.RequestType != "ThemSachMoi" && request.RequestType != "TaiBan")
                return (false, "Yêu cầu này không phải là yêu cầu thêm sách mới hoặc tái bản");

            if (request.Status != 0)
                return (false, "Yêu cầu này đã được xử lý trước đó");

            // Create new book
            var book = new Book
            {
                Title = request.RequestedTitle ?? "",
                Author = request.RequestedAuthor ?? "",
                Category = request.RequestedCategory,
                TotalQuantity = request.RequestedQuantity ?? 0,
                AvailableQuantity = request.RequestedQuantity ?? 0
            };

            _context.Books.Add(book);

            // Update request
            request.Status = 1;
            request.ApproverID = approverId;
            request.ApprovalDate = DateTime.Now;
            request.BookID = book.BookID;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error approving generic request {RequestId}", requestId);
            return (false, "Lỗi duyệt yêu cầu. Vui lòng thử lại.");
        }
    }

    public async Task<(bool Success, string ErrorMessage)> ApproveRenewalAsync(int requestId, int approverId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var request = await _context.Requests
                .FirstOrDefaultAsync(r => r.RequestID == requestId);

            if (request == null)
                return (false, "Không tìm thấy yêu cầu");

            if (request.RequestType != "GiaHan")
                return (false, "Yêu cầu này không phải là yêu cầu gia hạn");

            if (request.Status != 0)
                return (false, "Yêu cầu này đã được xử lý trước đó");

            // Find the original borrow request to extend due date
            var originalBorrow = await _context.Requests
                .FirstOrDefaultAsync(r => r.SenderID == request.SenderID 
                    && r.BookID == request.BookID
                    && r.RequestType == "Muon" 
                    && r.Status == 1
                    && r.DueDate.HasValue);

            if (originalBorrow == null)
                return (false, "Không tìm thấy yêu cầu mượn gốc");

            // Extend due date by 7 more days
            originalBorrow.DueDate = originalBorrow.DueDate.Value.AddDays(7);

            // Mark renewal request as approved
            request.Status = 1;
            request.ApproverID = approverId;
            request.ApprovalDate = DateTime.Now;
            request.DueDate = originalBorrow.DueDate;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error approving renewal request {RequestId}", requestId);
            return (false, "Lỗi duyệt yêu cầu. Vui lòng thử lại.");
        }
    }

    public async Task<(bool Success, string ErrorMessage)> RejectRequestAsync(
        int requestId, int approverId, string? rejectReason = null)
    {
        try
        {
            var request = await _context.Requests
                .FirstOrDefaultAsync(r => r.RequestID == requestId);

            if (request == null)
                return (false, "Không tìm thấy yêu cầu");

            if (request.Status != 0)
                return (false, "Yêu cầu này đã được xử lý trước đó");

            request.Status = 2;
            request.ApproverID = approverId;
            request.ApprovalDate = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(rejectReason))
            {
                request.Description = (request.Description ?? "") + 
                    (string.IsNullOrWhiteSpace(request.Description) ? "" : " | ") +
                    $"Lý do từ chối: {rejectReason}";
            }

            await _context.SaveChangesAsync();

            return (true, "");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting request {RequestId}", requestId);
            return (false, "Lỗi từ chối yêu cầu. Vui lòng thử lại.");
        }
    }
}
