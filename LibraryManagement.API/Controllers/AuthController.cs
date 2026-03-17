using Microsoft.AspNetCore.Mvc;
using LibraryManagement.API.Data.Repositories;
using LibraryManagement.API.DTOs;
using LibraryManagement.API.Services;

namespace LibraryManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthRepository _authRepository;
    private readonly JwtTokenProvider _jwtTokenProvider;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        AuthRepository authRepository,
        JwtTokenProvider jwtTokenProvider,
        ILogger<AuthController> logger)
    {
        _authRepository = authRepository;
        _jwtTokenProvider = jwtTokenProvider;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new LoginResponse
            {
                Success = false,
                Message = "Tên đăng nhập và mật khẩu không được để trống"
            });
        }

        var (success, user, errorMessage) = await _authRepository.LoginAsync(request.Username, request.Password);

        if (!success || user == null)
        {
            return Unauthorized(new LoginResponse
            {
                Success = false,
                Message = errorMessage
            });
        }

        // Get user's role
        var account = await _authRepository.GetUserByUsernameAsync(request.Username);
        if (account?.Account?.Role == null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new LoginResponse
            {
                Success = false,
                Message = "Lỗi lấy thông tin vai trò"
            });
        }

        // Generate token
        var token = _jwtTokenProvider.GenerateToken(user.UserID, user.Username, account.Account.Role.RoleName);

        _logger.LogInformation("User {Username} logged in successfully", request.Username);

        return Ok(new LoginResponse
        {
            Success = true,
            Message = "Đăng nhập thành công",
            Token = token,
            User = new UserDto
            {
                UserID = user.UserID,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                UserType = user.UserType,
                RoleName = account.Account.Role.RoleName
            }
        });
    }

    [HttpPost("register")]
    public async Task<ActionResult<RegisterResponse>> Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || 
            string.IsNullOrWhiteSpace(request.Password) || 
            string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.RoleName))
        {
            return BadRequest(new RegisterResponse
            {
                Success = false,
                Message = "Vui lòng điền đầy đủ thông tin bắt buộc"
            });
        }

        if (request.Password.Length < 6)
        {
            return BadRequest(new RegisterResponse
            {
                Success = false,
                Message = "Mật khẩu phải có ít nhất 6 ký tự"
            });
        }

        var (success, errorMessage) = await _authRepository.RegisterAsync(
            request.Username, request.Password, request.FullName,
            request.Email, request.Phone, request.RoleName);

        if (!success)
        {
            return BadRequest(new RegisterResponse
            {
                Success = false,
                Message = errorMessage
            });
        }

        _logger.LogInformation("New user {Username} registered successfully", request.Username);

        return Ok(new RegisterResponse
        {
            Success = true,
            Message = "Đăng ký tài khoản thành công"
        });
    }

    [HttpGet("validate-token")]
    public ActionResult<ApiResponse<bool>> ValidateToken()
    {
        var token = Request.Headers["Authorization"].ToString();
        if (string.IsNullOrEmpty(token))
        {
            return Ok(new ApiResponse<bool>
            {
                Success = false,
                Message = "Token không hợp lệ",
                Data = false
            });
        }

        var isValid = _jwtTokenProvider.ValidateToken(token.Replace("Bearer ", ""));
        return Ok(new ApiResponse<bool>
        {
            Success = isValid,
            Message = isValid ? "Token hợp lệ" : "Token không hợp lệ",
            Data = isValid
        });
    }
}
