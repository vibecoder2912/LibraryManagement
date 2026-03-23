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
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            _logger.LogWarning("[AUTH_CONTROLLER] Login attempt with missing credentials");
            return BadRequest(new ApiResponse<LoginResponse>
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
            return Unauthorized(new ApiResponse<LoginResponse>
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
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<LoginResponse>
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

        // Generate refresh token
        _logger.LogDebug("[AUTH_CONTROLLER] Generating refresh token for {Username}", request.Username);
        var refreshTokenString = _jwtTokenProvider.GenerateRefreshToken();
        var refreshTokenExpiryDate = _jwtTokenProvider.GetRefreshTokenExpiryDate();
        
        // Store refresh token in database
        _logger.LogDebug("[AUTH_CONTROLLER] Storing refresh token for AccountID: {AccountID}", account.AccountID);
        var refreshToken = await _authRepository.SaveRefreshTokenAsync(account.AccountID, refreshTokenString, refreshTokenExpiryDate);
        
        if (refreshToken == null)
        {
            _logger.LogWarning("[AUTH_CONTROLLER] Failed to save refresh token for {Username}. Continuing without refresh token.", request.Username);
        }

        return Ok(new ApiResponse<LoginResponse>
        {
            Success = true,
            Message = "Login Response Wrapper",
            Data = new LoginResponse
            {
                Success = true,
                Message = "Đăng nhập thành công",
                Token = token,
                RefreshToken = refreshTokenString,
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
            }
        });
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<RefreshTokenResponse>>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.Token) || string.IsNullOrWhiteSpace(request?.RefreshToken))
        {
            _logger.LogWarning("[AUTH_CONTROLLER] Refresh token attempt with missing credentials");
            return BadRequest(new ApiResponse<RefreshTokenResponse>
            {
                Success = false,
                Message = "Token và Refresh Token không được để trống"
            });
        }

        _logger.LogInformation("[AUTH_CONTROLLER] Token refresh request received");

        try
        {
            // Validate the refresh token from database
            _logger.LogDebug("[AUTH_CONTROLLER] Validating refresh token from database");
            var storedRefreshToken = await _authRepository.GetValidRefreshTokenAsync(request.RefreshToken);

            if (storedRefreshToken == null)
            {
                _logger.LogWarning("[AUTH_CONTROLLER] Refresh token validation failed");
                return Unauthorized(new ApiResponse<RefreshTokenResponse>
                {
                    Success = false,
                    Message = "Refresh token không hợp lệ hoặc đã hết hạn"
                });
            }

            // Extract principal from expired token
            _logger.LogDebug("[AUTH_CONTROLLER] Extracting principal from expired token");
            var principal = _jwtTokenProvider.GetPrincipalFromExpiredToken(request.Token);

            if (principal == null)
            {
                _logger.LogWarning("[AUTH_CONTROLLER] Failed to extract principal from token");
                return Unauthorized(new ApiResponse<RefreshTokenResponse>
                {
                    Success = false,
                    Message = "Token không hợp lệ"
                });
            }

            var userIdClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var usernameClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
            var roleClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            if (string.IsNullOrWhiteSpace(userIdClaim) || string.IsNullOrWhiteSpace(usernameClaim) || string.IsNullOrWhiteSpace(roleClaim))
            {
                _logger.LogWarning("[AUTH_CONTROLLER] Missing required claims in token");
                return Unauthorized(new ApiResponse<RefreshTokenResponse>
                {
                    Success = false,
                    Message = "Token không chứa thông tin cần thiết"
                });
            }

            // Generate new JWT token
            _logger.LogDebug("[AUTH_CONTROLLER] Generating new JWT token for user: {Username}", usernameClaim);
            var newToken = _jwtTokenProvider.GenerateToken(int.Parse(userIdClaim), usernameClaim, roleClaim);

            // Generate new refresh token
            _logger.LogDebug("[AUTH_CONTROLLER] Generating new refresh token");
            var newRefreshTokenString = _jwtTokenProvider.GenerateRefreshToken();
            var newRefreshTokenExpiryDate = _jwtTokenProvider.GetRefreshTokenExpiryDate();

            // Revoke old refresh token
            _logger.LogDebug("[AUTH_CONTROLLER] Revoking old refresh token");
            await _authRepository.RevokeRefreshTokenAsync(request.RefreshToken);

            // Store new refresh token
            _logger.LogDebug("[AUTH_CONTROLLER] Storing new refresh token");
            var newRefreshToken = await _authRepository.SaveRefreshTokenAsync(
                storedRefreshToken.AccountID,
                newRefreshTokenString,
                newRefreshTokenExpiryDate);

            if (newRefreshToken == null)
            {
                _logger.LogWarning("[AUTH_CONTROLLER] Failed to save new refresh token. Using old token as fallback.");
                newRefreshTokenString = request.RefreshToken;
            }

            _logger.LogInformation("[AUTH_CONTROLLER] Token refresh successful for user: {Username}", usernameClaim);

            return Ok(new ApiResponse<RefreshTokenResponse>
            {
                Success = true,
                Message = "Token refresh successful",
                Data = new RefreshTokenResponse
                {
                    Success = true,
                    Message = "Làm mới token thành công",
                    Token = newToken,
                    RefreshToken = newRefreshTokenString
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[AUTH_CONTROLLER] Error during token refresh");
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<RefreshTokenResponse>
            {
                Success = false,
                Message = "Lỗi làm mới token. Vui lòng đăng nhập lại."
            });
        }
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
