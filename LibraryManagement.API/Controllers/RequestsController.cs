using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LibraryManagement.API.Data.Repositories;
using LibraryManagement.API.DTOs;

namespace LibraryManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RequestsController : ControllerBase
{
    private readonly RequestRepository _requestRepository;
    private readonly ApprovalRepository _approvalRepository;
    private readonly ILogger<RequestsController> _logger;

    public RequestsController(
        RequestRepository requestRepository,
        ApprovalRepository approvalRepository,
        ILogger<RequestsController> logger)
    {
        _requestRepository = requestRepository;
        _approvalRepository = approvalRepository;
        _logger = logger;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId) ? userId : 0;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<int>>> SubmitRequest([FromBody] CreateRequestDto request)
    {
        var userId = GetUserId();
        if (userId == 0)
        {
            return Unauthorized(new ApiResponse<int>
            {
                Success = false,
                Message = "Người dùng không được xác định"
            });
        }

        if (string.IsNullOrWhiteSpace(request.RequestType))
        {
            return BadRequest(new ApiResponse<int>
            {
                Success = false,
                Message = "Loại yêu cầu không hợp lệ"
            });
        }

        try
        {
            var (success, requestId, errorMessage) = await _requestRepository.SubmitRequestAsync(
                userId, request.BookID, request.RequestType, request.Description,
                request.RequestedTitle, request.RequestedAuthor, request.RequestedCategory,
                request.RequestedQuantity);

            if (!success)
            {
                return BadRequest(new ApiResponse<int>
                {
                    Success = false,
                    Message = errorMessage
                });
            }

            _logger.LogInformation("Request submitted by user {UserId}: {RequestType}", userId, request.RequestType);

            return CreatedAtAction(nameof(GetRequestById), new { id = requestId },
                new ApiResponse<int>
                {
                    Success = true,
                    Message = "Yêu cầu đã được gửi thành công",
                    Data = requestId
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting request");
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<int>
            {
                Success = false,
                Message = "Lỗi gửi yêu cầu"
            });
        }
    }

    [HttpGet("my")]
    public async Task<ActionResult<ApiResponse<List<RequestDto>>>> GetMyRequests([FromQuery] int? status = null)
    {
        var userId = GetUserId();
        if (userId == 0)
        {
            return Unauthorized(new ApiResponse<List<RequestDto>>
            {
                Success = false,
                Message = "Người dùng không được xác định"
            });
        }

        try
        {
            var requests = await _requestRepository.GetUserRequestsAsync(userId, status);
            return Ok(new ApiResponse<List<RequestDto>>
            {
                Success = true,
                Message = "Lấy danh sách yêu cầu thành công",
                Data = requests
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user requests for {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<List<RequestDto>>
            {
                Success = false,
                Message = "Lỗi lấy danh sách yêu cầu"
            });
        }
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<ActionResult<ApiResponse<List<RequestDto>>>> GetPendingRequests([FromQuery] string? requestType = null)
    {
        try
        {
            var requests = await _requestRepository.GetPendingRequestsAsync(requestType);
            return Ok(new ApiResponse<List<RequestDto>>
            {
                Success = true,
                Message = "Lấy danh sách yêu cầu chờ duyệt thành công",
                Data = requests
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching pending requests");
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<List<RequestDto>>
            {
                Success = false,
                Message = "Lỗi lấy danh sách yêu cầu"
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<RequestDto>>> GetRequestById(int id)
    {
        try
        {
            var request = await _requestRepository.GetRequestByIdAsync(id);
            if (request == null)
            {
                return NotFound(new ApiResponse<RequestDto>
                {
                    Success = false,
                    Message = "Không tìm thấy yêu cầu"
                });
            }

            return Ok(new ApiResponse<RequestDto>
            {
                Success = true,
                Message = "Lấy thông tin yêu cầu thành công",
                Data = request
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching request {RequestId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<RequestDto>
            {
                Success = false,
                Message = "Lỗi lấy thông tin yêu cầu"
            });
        }
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<ActionResult<ApiResponse<object>>> ApproveRequest(int id, [FromBody] ApproveRequestDto request)
    {
        var userId = GetUserId();
        if (userId == 0)
        {
            return Unauthorized(new ApiResponse<object>
            {
                Success = false,
                Message = "Người dùng không được xác định"
            });
        }

        try
        {
            var targetRequest = await _requestRepository.GetRequestByIdAsync(id);
            if (targetRequest == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy yêu cầu"
                });
            }

            (bool success, string errorMessage) result = targetRequest.RequestType switch
            {
                "Muon" => await _approvalRepository.ApproveBorrowAsync(id, userId),
                "Tra" => await _approvalRepository.ApproveReturnAsync(id, userId),
                "ThemSachMoi" or "TaiBan" => await _approvalRepository.ApproveGenericRequestAsync(id, userId),
                "GiaHan" => await _approvalRepository.ApproveRenewalAsync(id, userId),
                _ => (false, "Loại yêu cầu không hợp lệ")
            };

            if (!result.success)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result.errorMessage
                });
            }

            _logger.LogInformation("Request {RequestId} approved by user {UserId}", id, userId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Duyệt yêu cầu thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving request {RequestId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
            {
                Success = false,
                Message = "Lỗi duyệt yêu cầu"
            });
        }
    }

    [HttpPut("{id}/reject")]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<ActionResult<ApiResponse<object>>> RejectRequest(int id, [FromBody] RejectRequestDto request)
    {
        var userId = GetUserId();
        if (userId == 0)
        {
            return Unauthorized(new ApiResponse<object>
            {
                Success = false,
                Message = "Người dùng không được xác định"
            });
        }

        try
        {
            var (success, errorMessage) = await _approvalRepository.RejectRequestAsync(id, userId, request.RejectReason);

            if (!success)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = errorMessage
                });
            }

            _logger.LogInformation("Request {RequestId} rejected by user {UserId}", id, userId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Từ chối yêu cầu thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting request {RequestId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
            {
                Success = false,
                Message = "Lỗi từ chối yêu cầu"
            });
        }
    }
}
