using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LibraryManagement.API.Data.Repositories;
using LibraryManagement.API.DTOs;

namespace LibraryManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly AdminRepository _adminRepository;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        AdminRepository adminRepository,
        ILogger<AdminController> logger)
    {
        _adminRepository = adminRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get all users in the system
    /// </summary>
    [HttpGet("users")]
    public async Task<ActionResult<ApiResponse<List<AdminUserDto>>>> GetAllUsers()
    {
        try
        {
            var users = await _adminRepository.GetAllUsersAsync();
            return Ok(new ApiResponse<List<AdminUserDto>>
            {
                Success = true,
                Message = "Lấy danh sách người dùng thành công",
                Data = users
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all users");
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<List<AdminUserDto>>
            {
                Success = false,
                Message = "Lỗi lấy danh sách người dùng"
            });
        }
    }

    /// <summary>
    /// Get users by type/role
    /// </summary>
    [HttpGet("users/by-type/{userType}")]
    public async Task<ActionResult<ApiResponse<List<AdminUserDto>>>> GetUsersByType(string userType)
    {
        try
        {
            var users = await _adminRepository.GetUsersByTypeAsync(userType);
            return Ok(new ApiResponse<List<AdminUserDto>>
            {
                Success = true,
                Message = "Lấy danh sách người dùng thành công",
                Data = users
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching users by type {UserType}", userType);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<List<AdminUserDto>>
            {
                Success = false,
                Message = "Lỗi lấy danh sách người dùng"
            });
        }
    }

    /// <summary>
    /// Get a specific user by ID
    /// </summary>
    [HttpGet("users/{id}")]
    public async Task<ActionResult<ApiResponse<AdminUserDto>>> GetUserById(int id)
    {
        try
        {
            var user = await _adminRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(new ApiResponse<AdminUserDto>
                {
                    Success = false,
                    Message = "Người dùng không được tìm thấy"
                });
            }

            return Ok(new ApiResponse<AdminUserDto>
            {
                Success = true,
                Message = "Lấy thông tin người dùng thành công",
                Data = user
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<AdminUserDto>
            {
                Success = false,
                Message = "Lỗi lấy thông tin người dùng"
            });
        }
    }

    /// <summary>
    /// Update user information
    /// </summary>
    [HttpPut("users/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateUser(int id, [FromBody] UpdateUserDto updateDto)
    {
        try
        {
            if (id != updateDto.UserID)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "ID người dùng không khớp"
                });
            }

            var (success, message) = await _adminRepository.UpdateUserAsync(updateDto);
            
            if (!success)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = message
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = message,
                Data = null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
            {
                Success = false,
                Message = "Lỗi cập nhật thông tin người dùng"
            });
        }
    }

    /// <summary>
    /// Delete a user
    /// </summary>
    [HttpDelete("users/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteUser(int id)
    {
        try
        {
            var (success, message) = await _adminRepository.DeleteUserAsync(id);

            if (!success)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = message
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = message,
                Data = null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
            {
                Success = false,
                Message = "Lỗi xóa người dùng"
            });
        }
    }

    /// <summary>
    /// Get dashboard statistics
    /// </summary>
    [HttpGet("statistics")]
    public async Task<ActionResult<ApiResponse<DashboardStatisticsDto>>> GetDashboardStatistics()
    {
        try
        {
            var stats = await _adminRepository.GetDashboardStatisticsAsync();
            return Ok(new ApiResponse<DashboardStatisticsDto>
            {
                Success = true,
                Message = "Lấy thống kê thành công",
                Data = stats
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching dashboard statistics");
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<DashboardStatisticsDto>
            {
                Success = false,
                Message = "Lỗi lấy thống kê"
            });
        }
    }

    /// <summary>
    /// Reset user password to default (admin only)
    /// </summary>
    [HttpPut("users/{id}/password")]
    public async Task<ActionResult<ApiResponse<object>>> ResetUserPassword(int id, [FromBody] ResetPasswordDto resetDto)
    {
        try
        {
            if (id != resetDto.UserID)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "ID người dùng không khớp"
                });
            }

            var (success, message) = await _adminRepository.ResetUserPasswordAsync(id, resetDto.NewPassword);

            if (!success)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = message
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = message,
                Data = null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for user {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
            {
                Success = false,
                Message = "Lỗi đặt lại mật khẩu"
            });
        }
    }
}
