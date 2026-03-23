using Azure.Core;
using Azure.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using System.Data.Common;

namespace LibraryManagement.API.Data;

// Interceptor to add AccessToken to SqlConnections created by EF Core
public class AzureSqlConnectionInterceptor : DbConnectionInterceptor
{
    private readonly TokenCredential _credential;
    private readonly ILogger<AzureSqlConnectionInterceptor> _logger;
    private readonly string _scope = "https://database.windows.net/.default";

    public AzureSqlConnectionInterceptor(TokenCredential credential, ILogger<AzureSqlConnectionInterceptor> logger)
    {
        _credential = credential;
        _logger = logger;
    }

    public override InterceptionResult ConnectionOpening(DbConnection connection, ConnectionEventData eventData, InterceptionResult result)
    {
        ApplyAccessToken(connection);
        return result;
    }

    public override async ValueTask<InterceptionResult> ConnectionOpeningAsync(DbConnection connection, ConnectionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
    {
        await ApplyAccessTokenAsync(connection, cancellationToken);
        return result;
    }

    private void ApplyAccessToken(DbConnection connection)
    {
        if (connection is SqlConnection sqlConnection)
        {
            var cs = sqlConnection.ConnectionString;
            if (!string.IsNullOrWhiteSpace(cs) && cs.Contains("Active Directory", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var token = _credential.GetToken(new TokenRequestContext(new[] { _scope }), CancellationToken.None);
                    sqlConnection.AccessToken = token.Token;
                    _logger.LogDebug("[AZURE_SQL_INTERCEPTOR] Applied AccessToken to SqlConnection (sync)");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "[AZURE_SQL_INTERCEPTOR] Failed to acquire access token for Azure SQL (sync)");
                }
            }
            else
            {
                _logger.LogDebug("[AZURE_SQL_INTERCEPTOR] Connection string does not indicate Azure AD authentication; skipping token injection (sync)");
            }
        }
    }

    private async ValueTask ApplyAccessTokenAsync(DbConnection connection, CancellationToken cancellationToken = default)
    {
        if (connection is SqlConnection sqlConnection)
        {
            var cs = sqlConnection.ConnectionString;
            if (!string.IsNullOrWhiteSpace(cs) && cs.Contains("Active Directory", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var token = await _credential.GetTokenAsync(new TokenRequestContext(new[] { _scope }), cancellationToken).ConfigureAwait(false);
                    sqlConnection.AccessToken = token.Token;
                    _logger.LogDebug("[AZURE_SQL_INTERCEPTOR] Applied AccessToken to SqlConnection (async)");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "[AZURE_SQL_INTERCEPTOR] Failed to acquire access token for Azure SQL (async)");
                }
            }
            else
            {
                _logger.LogDebug("[AZURE_SQL_INTERCEPTOR] Connection string does not indicate Azure AD authentication; skipping token injection (async)");
            }
        }
    }
}
