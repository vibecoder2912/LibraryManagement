using Microsoft.Extensions.Configuration;

namespace LibraryManagement;

public static class AppConfig
{
    private static readonly IConfiguration _configuration;

    static AppConfig()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
    }

    public static string ConnectionString =>
        _configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' not found in appsettings.json");

    public static string SmtpHost => _configuration["Smtp:Host"] ?? "smtp.gmail.com";
    public static int SmtpPort => int.TryParse(_configuration["Smtp:Port"], out var p) ? p : 587;
    public static string SenderEmail => _configuration["Smtp:SenderEmail"] ?? "";
    public static string SenderPassword => _configuration["Smtp:SenderPassword"] ?? "";
    public static string SenderDisplayName => _configuration["Smtp:SenderDisplayName"] ?? "Library Management System";
    public static bool SmtpEnableSsl => bool.TryParse(_configuration["Smtp:EnableSsl"], out var v) ? v : true;
    public static int SmtpTimeoutMs => int.TryParse(_configuration["Smtp:TimeoutMs"], out var t) ? t : 15000;
}
