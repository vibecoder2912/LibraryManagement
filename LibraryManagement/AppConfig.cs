using Microsoft.Extensions.Configuration;

namespace LibraryManagement;

public static class AppConfig
{
    private static readonly IConfiguration _configuration;
    private static string? _jwtToken;
    private static int _currentUserId;
    private static string? _currentUsername;
    private static string? _currentRoleName;

    static AppConfig()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
    }

    // Database Configuration (Legacy - kept for backward compatibility)
    public static string ConnectionString =>
        _configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' not found in appsettings.json");

    // API Configuration
    public static string ApiBaseUrl 
    {
        get => _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:5001";
        set { }
    }

    public static int ApiTimeout => int.TryParse(_configuration["ApiSettings:Timeout"], out var t) ? t : 30;
    public static bool ApiLoggingEnabled => bool.TryParse(_configuration["ApiSettings:EnableLogging"], out var v) ? v : true;

    // JWT Token Management
    public static string? JwtToken
    {
        get => _jwtToken;
        set => _jwtToken = value;
    }

    public static int CurrentUserId
    {
        get => _currentUserId;
        set => _currentUserId = value;
    }

    public static string? CurrentUsername
    {
        get => _currentUsername;
        set => _currentUsername = value;
    }

    public static string? CurrentRoleName
    {
        get => _currentRoleName;
        set => _currentRoleName = value;
    }

    public static bool IsAuthenticated => !string.IsNullOrEmpty(_jwtToken);

    public static void ClearAuthentication()
    {
        _jwtToken = null;
        _currentUserId = 0;
        _currentUsername = null;
        _currentRoleName = null;
    }

    // SMTP Configuration (Legacy)
    public static string SmtpHost => _configuration["Smtp:Host"] ?? "smtp.gmail.com";
    public static int SmtpPort => int.TryParse(_configuration["Smtp:Port"], out var p) ? p : 587;
    public static string SenderEmail => _configuration["Smtp:SenderEmail"] ?? "";
    public static string SenderPassword => _configuration["Smtp:SenderPassword"] ?? "";
    public static string SenderDisplayName => _configuration["Smtp:SenderDisplayName"] ?? "Library Management System";
    public static bool SmtpEnableSsl => bool.TryParse(_configuration["Smtp:EnableSsl"], out var v) ? v : true;
    public static int SmtpTimeoutMs => int.TryParse(_configuration["Smtp:TimeoutMs"], out var t) ? t : 15000;
}
