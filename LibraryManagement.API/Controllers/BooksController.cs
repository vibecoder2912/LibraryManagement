using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LibraryManagement.API.Data.Repositories;
using LibraryManagement.API.DTOs;

namespace LibraryManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly BookRepository _bookRepository;
    private readonly ILogger<BooksController> _logger;

    public BooksController(
        BookRepository bookRepository,
        ILogger<BooksController> logger)
    {
        _bookRepository = bookRepository;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<List<BookDto>>>> GetAllBooks([FromQuery] bool onlyAvailable = false)
    {
        try
        {
            var books = await _bookRepository.GetAllBooksAsync(onlyAvailable);
            return Ok(new ApiResponse<List<BookDto>>
            {
                Success = true,
                Message = "Lấy danh sách sách thành công",
                Data = books
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching books");
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<List<BookDto>>
            {
                Success = false,
                Message = $"Lỗi lấy danh sách sách: {ex.Message} {ex.InnerException?.Message ?? string.Empty}"
            });
        }
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<BookDto>>> GetBookById(int id)
    {
        try
        {
            var book = await _bookRepository.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound(new ApiResponse<BookDto>
                {
                    Success = false,
                    Message = "Không tìm thấy sách"
                });
            }

            return Ok(new ApiResponse<BookDto>
            {
                Success = true,
                Message = "Lấy thông tin sách thành công",
                Data = book
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching book {BookId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<BookDto>
            {
                Success = false,
                Message = "Lỗi lấy thông tin sách"
            });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<ActionResult<ApiResponse<BookDto>>> AddBook([FromBody] CreateBookRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || 
            string.IsNullOrWhiteSpace(request.Author) ||
            request.Quantity <= 0)
        {
            return BadRequest(new ApiResponse<BookDto>
            {
                Success = false,
                Message = "Thông tin sách không hợp lệ"
            });
        }

        try
        {
            var (success, newBookId, errorMessage) = await _bookRepository.AddBookAsync(
                request.Title, request.Author, request.Category, request.Quantity);

            if (!success)
            {
                return BadRequest(new ApiResponse<BookDto>
                {
                    Success = false,
                    Message = errorMessage
                });
            }

            var newBook = await _bookRepository.GetBookByIdAsync(newBookId);
            _logger.LogInformation("New book created: {BookId}", newBookId);

            return CreatedAtAction(nameof(GetBookById), new { id = newBookId }, 
                new ApiResponse<BookDto>
                {
                    Success = true,
                    Message = "Thêm sách thành công",
                    Data = newBook
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding book");
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<BookDto>
            {
                Success = false,
                Message = "Lỗi thêm sách"
            });
        }
    }

    [HttpPut("{id}/stock")]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateBookStock(int id, [FromBody] UpdateBookStockRequest request)
    {
        if (request.QuantityChange == 0)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Số lượng cập nhật phải khác 0"
            });
        }

        try
        {
            var (success, errorMessage) = await _bookRepository.UpdateBookStockAsync(id, request.QuantityChange);

            if (!success)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = errorMessage
                });
            }

            _logger.LogInformation("Book stock updated: {BookId}", id);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Cập nhật kho sách thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating book stock {BookId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
            {
                Success = false,
                Message = "Lỗi cập nhật kho"
            });
        }
    }

    [HttpGet("statistics")]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<ActionResult<ApiResponse<List<BookStatisticsDto>>>> GetStatistics()
    {
        try
        {
            var stats = await _bookRepository.GetBookStatisticsAsync();
            return Ok(new ApiResponse<List<BookStatisticsDto>>
            {
                Success = true,
                Message = "Lấy thống kê sách thành công",
                Data = stats
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching book statistics");
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<List<BookStatisticsDto>>
            {
                Success = false,
                Message = "Lỗi lấy thống kê"
            });
        }
    }
}
