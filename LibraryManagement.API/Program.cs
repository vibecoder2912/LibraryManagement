using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using LibraryManagement.API.Data;
using LibraryManagement.API.Data.Repositories;
using LibraryManagement.API.Services;
using Azure.Identity;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Resolve Connection String (Local vs Azure)
string connectionString;
if (builder.Environment.IsProduction())
{
    // Azure: Read from App Service Configuration / Environment Variables
    connectionString = Environment.GetEnvironmentVariable("SQLAZURE_CONNECTIONSTRING") 
        ?? builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string not configured for production");
    Console.WriteLine("[INIT] Using Azure connection string from environment variable");
}
else if (builder.Environment.IsDevelopment())
{
    // Local development
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string not configured for development");
    Console.WriteLine("[INIT] Using local development connection string");
}
else
{
    throw new InvalidOperationException("Unknown environment");
}

// Add services to the container
// Register a TokenCredential for Azure AD authentication (DefaultAzureCredential will use
// Visual Studio credentials when running locally and Managed Identity when running in Azure)
builder.Services.AddSingleton<Azure.Core.TokenCredential>(_ => new DefaultAzureCredential());

// Register a connection interceptor that will set the AccessToken on SqlConnection instances
builder.Services.AddSingleton<LibraryManagement.API.Data.AzureSqlConnectionInterceptor>();

builder.Services.AddDbContext<LibraryManagementDbContext>((serviceProvider, options) =>
{
    // Use a SqlConnection via connection string; AccessToken will be applied by the interceptor
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.MigrationsAssembly("LibraryManagement.API");
        sqlOptions.CommandTimeout(30);
        sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
    });

    // Add the interceptor which injects Azure AD tokens into the SqlConnection before opening
    var interceptor = serviceProvider.GetRequiredService<LibraryManagement.API.Data.AzureSqlConnectionInterceptor>();
    options.AddInterceptors(interceptor);
});

// Register repositories
builder.Services.AddScoped<AuthRepository>();
builder.Services.AddScoped<BookRepository>();
builder.Services.AddScoped<RequestRepository>();
builder.Services.AddScoped<ApprovalRepository>();
builder.Services.AddScoped<AdminRepository>();

// Add JWT Authentication. The key comes from configuration: the Jwt__SecretKey
// environment variable, appsettings*.json, or dotnet user-secrets in Development.
var jwtOptions = builder.Configuration.GetSection("Jwt");
var secretKey = builder.Configuration["Jwt:SecretKey"];
if (string.IsNullOrWhiteSpace(secretKey))
{
    throw new InvalidOperationException(
        "JWT signing key is not configured. Set the Jwt__SecretKey environment variable, " +
        "or use 'dotnet user-secrets set \"Jwt:SecretKey\" <key>' in Development.");
}

var key = Encoding.ASCII.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtOptions["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtOptions["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Add custom services
builder.Services.AddScoped<JwtTokenProvider>();

// Add logging
builder.Services.AddLogging(config =>
{
    config.ClearProviders();
    config.AddConsole();
    if (builder.Environment.IsDevelopment())
    {
        config.AddDebug();
        config.SetMinimumLevel(LogLevel.Debug);
    }
    else
    {
        config.SetMinimumLevel(LogLevel.Information);
    }
});

// Add controllers with JSON serialization and UTF-8 support
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = false;
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping; // Support Unicode
    });

// Add Swagger/OpenAPI
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => "Library API is Online");
app.Run();
