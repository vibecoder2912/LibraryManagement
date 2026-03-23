using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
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

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            _logger.LogWarning("[AUTH_CONTROLLER] Login attempt with missing credentials");
            return BadRequest(new LoginResponse
            {
                Success = false,
                Message = "Tên đăng nhập và mật khẩu không được để trống"
            });
        }

        _logger.LogInformation("[AUTH_CONTROLLER] Login request received for user: {Username}", request.Username);

        var (success, user, errorMessage) = await _authRepository.LoginAsync(request.Username, request.Password);

        if (!success || user == null)
        {
            _logger.LogWarning("[AUTH_CONTROLLER] Login failed for {Username}: {Message}", request.Username, errorMessage);
            return Unauthorized(new LoginResponse
            {
                Success = false,
                Message = errorMessage ?? "Lỗi đăng nhập không xác định"
            });
        }

        // Get account with role information
        _logger.LogDebug("[AUTH_CONTROLLER] Fetching account role for {Username}", request.Username);
        var account = await _authRepository.GetAccountByUsernameAsync(request.Username);
        if (account?.Role == null)
        {
            _logger.LogError("[AUTH_CONTROLLER] Critical error: Role information missing for {Username}", request.Username);
            return StatusCode(StatusCodes.Status500InternalServerError, new LoginResponse
            {
                Success = false,
                Message = "Lỗi lấy thông tin vai trò. Vui lòng liên hệ quản trị viên."
            });
        }

        // Generate token
        _logger.LogDebug("[AUTH_CONTROLLER] Generating JWT token for {Username} with role {Role}", 
            request.Username, account.Role.RoleName);
        var token = _jwtTokenProvider.GenerateToken(user.UserID, user.Username, account.Role.RoleName);

        _logger.LogInformation("[AUTH_CONTROLLER] Login successful for {Username}. User ID: {UserId}, Role: {Role}", 
            request.Username, user.UserID, account.Role.RoleName);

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
                RoleName = account.Role.RoleName
            }
        });
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<RegisterResponse>>> Register([FromBody] RegisterRequest request)
    {
        // Log incoming request for debugging
        _logger.LogInformation("[REGISTER_CONTROLLER] Registration request received");
        _logger.LogDebug("[REGISTER_CONTROLLER] Username: {Username}, FullName: {FullName}, Email: {Email}, Role: {Role}",
            request?.Username, request?.FullName, request?.Email, request?.RoleName);

        // Validate model state
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            var validationErrors = string.Join("; ", errors);
            _logger.LogWarning("[REGISTER_CONTROLLER] Model validation failed: {Errors}", validationErrors);

            return BadRequest(new ApiResponse<RegisterResponse>
            {
                Success = false,
                Message = $"Validation error: {validationErrors}"
            });
        }

        // Null check and additional validation
        if (request == null || string.IsNullOrWhiteSpace(request.Username) || 
            string.IsNullOrWhiteSpace(request.Password) || 
            string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.RoleName))
        {
            _logger.LogWarning("[REGISTER_CONTROLLER] Missing required fields in registration request");
            return BadRequest(new ApiResponse<RegisterResponse>
            {
                Success = false,
                Message = "Missing required fields: Username, Password, FullName, and RoleName are mandatory"
            });
        }

        if (request.Password.Length < 6)
        {
            _logger.LogWarning("[REGISTER_CONTROLLER] Password too short for user {Username}", request.Username);
            return BadRequest(new ApiResponse<RegisterResponse>
            {
                Success = false,
                Message = "Password must be at least 6 characters"
            });
        }

        // Validate email format if provided
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var emailAttr = new System.ComponentModel.DataAnnotations.EmailAddressAttribute();
            if (!emailAttr.IsValid(request.Email))
            {
                _logger.LogWarning("[REGISTER_CONTROLLER] Invalid email format: {Email}", request.Email);
                return BadRequest(new ApiResponse<RegisterResponse>
                {
                    Success = false,
                    Message = "Invalid email address format"
                });
            }
        }

        _logger.LogInformation("[REGISTER_CONTROLLER] Validation passed. Calling RegisterAsync for {Username}", request.Username);

        var (success, errorMessage) = await _authRepository.RegisterAsync(
            request.Username, request.Password, request.FullName,
            request.Email, request.Phone, request.RoleName);

        if (!success)
        {
            _logger.LogWarning("[REGISTER_CONTROLLER] Registration failed for {Username}: {Error}", request.Username, errorMessage);
            return BadRequest(new ApiResponse<RegisterResponse>
            {
                Success = false,
                Message = errorMessage ?? "Registration failed. Please try again or contact administrator."
            });
        }

        _logger.LogInformation("[REGISTER_CONTROLLER] Registration successful for {Username}", request.Username);

        return Ok(new ApiResponse<RegisterResponse>
        {
            Success = true,
            Message = "Account registered successfully. Please log in with your credentials.",
            Data = new RegisterResponse { Success = true, Message = "Registered" }
        });
    }

    [AllowAnonymous]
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
