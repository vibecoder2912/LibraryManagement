using Microsoft.Extensions.Configuration;

namespace LibraryManagement;

public static class AppConfig
{
    private static readonly IConfiguration _configuration;
    private static string? _jwtToken;
    private static string? _refreshToken;
    private static int _currentUserId;
    private static string? _currentUsername;
    private static string? _currentRoleName;
    private static string? _cachedApiBaseUrl; // Cache to track what URL is being used

    static AppConfig()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        // Initialize and validate configuration on startup
        InitializeAndValidateConfiguration();
    }

    /// <summary>
    /// Initialize and validate all critical configuration on startup
    /// </summary>
    private static void InitializeAndValidateConfiguration()
    {
        try
        {
            var apiBaseUrl = _configuration["ApiSettings:BaseUrl"];
            Console.WriteLine($"\n{'='*70}");
            Console.WriteLine($"[CONFIG INIT] Configuration Loading:");
            Console.WriteLine($"  - appsettings.json BaseUrl: {apiBaseUrl ?? "(null)"}");
            Console.WriteLine($"  - AppContext.BaseDirectory: {AppContext.BaseDirectory}");
            
            if (string.IsNullOrWhiteSpace(apiBaseUrl))
            {
                Console.WriteLine($"  ⚠️  BaseUrl not found in config, using Azure production default");
                apiBaseUrl = "https://library-mgmt-egc9fjebaydtfkby.southeastasia-01.azurewebsites.net";
            }

            // Validate URL format
            if (!apiBaseUrl.StartsWith("https://") && !apiBaseUrl.StartsWith("http://localhost"))
            {
                Console.WriteLine($"  ❌ ERROR: Invalid URL format: {apiBaseUrl}");
                Console.WriteLine($"  ✓  Must start with: https:// (for Azure) or http://localhost (for dev)");
                throw new InvalidOperationException($"Invalid API URL: {apiBaseUrl}");
            }

            // Validate no port 80 in HTTPS URL
            if (apiBaseUrl.Contains(":80") && apiBaseUrl.StartsWith("https://"))
            {
                Console.WriteLine($"  ❌ ERROR: HTTPS URL cannot use port 80: {apiBaseUrl}");
                throw new InvalidOperationException($"HTTPS URL cannot use port 80");
            }

            // Normalize stored base URL: trim whitespace and remove any trailing slash
            _cachedApiBaseUrl = apiBaseUrl.Trim().TrimEnd('/');
            
            Console.WriteLine($"  ✓  Final ApiBaseUrl: {_cachedApiBaseUrl}");
            Console.WriteLine($"  ✓  ApiTimeout: {ApiTimeout}s");
            Console.WriteLine($"  ✓  Configuration: VALID");
            Console.WriteLine($"{'='*70}\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Configuration Error: {ex.Message}");
            Console.WriteLine($"{'='*70}\n");
            throw;
        }
    }

    // Database Configuration (Legacy - kept for backward compatibility)
    public static string ConnectionString =>
        _configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' not found in appsettings.json");

    /// <summary>
    /// API Base URL - with validation and debugging
    /// </summary>
    public static string ApiBaseUrl
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_cachedApiBaseUrl))
                return _cachedApiBaseUrl;

            var baseUrl = _configuration["ApiSettings:BaseUrl"];
            
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                // Production default (Azure)
                baseUrl = "https://library-mgmt-egc9fjebaydtfkby.southeastasia-01.azurewebsites.net";
                Console.WriteLine($"[CONFIG] ApiBaseUrl not configured in appsettings.json, using Azure default: {baseUrl}");
            }

            // Final validation and normalization before returning
            baseUrl = baseUrl.Trim();
            if (!baseUrl.StartsWith("https://") && !baseUrl.StartsWith("http://localhost"))
            {
                throw new InvalidOperationException($"❌ CRITICAL: Invalid API URL: {baseUrl}\nMust be HTTPS (Azure) or HTTP://localhost (dev)");
            }
            _cachedApiBaseUrl = baseUrl.TrimEnd('/');
            return baseUrl;
        }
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

    public static string? RefreshToken
    {
        get => _refreshToken;
        set => _refreshToken = value;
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
        _refreshToken = null;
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
