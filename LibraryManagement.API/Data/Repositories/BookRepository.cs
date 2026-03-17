using Microsoft.EntityFrameworkCore;
using LibraryManagement.API.Models;
using LibraryManagement.API.DTOs;

namespace LibraryManagement.API.Data.Repositories;

public class BookRepository
{
    private readonly LibraryManagementDbContext _context;
    private readonly ILogger<BookRepository> _logger;

    public BookRepository(LibraryManagementDbContext context, ILogger<BookRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<BookDto>> GetAllBooksAsync(bool onlyAvailable = false)
    {
        try
        {
            var query = _context.Books.AsQueryable();

            if (onlyAvailable)
            {
                query = query.Where(b => b.AvailableQuantity > 0);
            }

            var books = await query
                .OrderBy(b => b.Title)
                .ToListAsync();

            return books.Select(b => new BookDto
            {
                BookID = b.BookID,
                Title = b.Title,
                Author = b.Author,
                Category = b.Category,
                TotalQuantity = b.TotalQuantity,
                AvailableQuantity = b.AvailableQuantity
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching books");
            throw;
        }
    }

    public async Task<BookDto?> GetBookByIdAsync(int bookId)
    {
        try
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.BookID == bookId);

            if (book == null)
                return null;

            return new BookDto
            {
                BookID = book.BookID,
                Title = book.Title,
                Author = book.Author,
                Category = book.Category,
                TotalQuantity = book.TotalQuantity,
                AvailableQuantity = book.AvailableQuantity
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching book {BookId}", bookId);
            throw;
        }
    }

    public async Task<(bool Success, int NewBookId, string ErrorMessage)> AddBookAsync(
        string title, string author, string? category, int quantity)
    {
        try
        {
            if (quantity <= 0)
                return (false, 0, "Số lượng phải lớn hơn 0");

            var book = new Book
            {
                Title = title,
                Author = author,
                Category = category,
                TotalQuantity = quantity,
                AvailableQuantity = quantity
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return (true, book.BookID, "");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding book {Title}", title);
            return (false, 0, "Lỗi thêm sách. Vui lòng thử lại.");
        }
    }

    public async Task<(bool Success, string ErrorMessage)> UpdateBookStockAsync(int bookId, int quantityChange)
    {
        try
        {
            if (quantityChange == 0)
                return (false, "Số lượng cập nhật phải khác 0");

            var book = await _context.Books.FirstOrDefaultAsync(b => b.BookID == bookId);
            if (book == null)
                return (false, "Không tìm thấy sách");

            var newAvailable = book.AvailableQuantity + quantityChange;
            if (newAvailable < 0)
                return (false, "Số lượng sách còn không đủ");

            if (newAvailable > book.TotalQuantity)
            {
                book.TotalQuantity = newAvailable;
            }

            book.AvailableQuantity = newAvailable;
            await _context.SaveChangesAsync();

            return (true, "");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating stock for book {BookId}", bookId);
            return (false, "Lỗi cập nhật kho. Vui lòng thử lại.");
        }
    }

    public async Task<List<BookStatisticsDto>> GetBookStatisticsAsync()
    {
        try
        {
            var books = await _context.Books
                .Include(b => b.Requests)
                .OrderByDescending(b => 
                    b.TotalQuantity > 0 
                        ? ((decimal)(b.TotalQuantity - b.AvailableQuantity) * 100) / b.TotalQuantity
                        : 0)
                .ThenBy(b => b.Title)
                .ToListAsync();

            var statistics = books.Select(b => new BookStatisticsDto
            {
                BookID = b.BookID,
                Title = b.Title,
                Author = b.Author,
                Category = b.Category,
                TotalQuantity = b.TotalQuantity,
                AvailableQuantity = b.AvailableQuantity,
                BorrowedQuantity = b.TotalQuantity - b.AvailableQuantity,
                PendingBorrowRequests = b.Requests
                    .Count(r => r.RequestType == "Muon" && r.Status == 0),
                UsagePercentage = b.TotalQuantity > 0 
                    ? Math.Round(((decimal)(b.TotalQuantity - b.AvailableQuantity) * 100) / b.TotalQuantity, 2)
                    : 0
            }).ToList();

            return statistics;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching book statistics");
            throw;
        }
    }
}
