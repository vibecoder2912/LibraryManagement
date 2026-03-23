using System.Data;
using Microsoft.Data.SqlClient;
using Azure.Identity;
using Azure.Core;

namespace LibraryManagement.Data;

public static class DatabaseHelper
{
    public static SqlConnection CreateConnection()
    {
        var conn = new SqlConnection(AppConfig.ConnectionString);

        // If connection string indicates Azure AD authentication, attempt to set AccessToken.
        // When running locally, DefaultAzureCredential will pick up Visual Studio / Azure CLI credentials.
        try
        {
            if (!string.IsNullOrWhiteSpace(AppConfig.ConnectionString) && AppConfig.ConnectionString.Contains("Active Directory", StringComparison.OrdinalIgnoreCase))
            {
                var cred = new DefaultAzureCredential();
                var token = cred.GetToken(new TokenRequestContext(new[] { "https://database.windows.net/.default" }));
                conn.AccessToken = token.Token;
            }
        }
        catch
        {
            // If token acquisition fails locally, fall back to connection string behavior (will raise at open)
        }

        return conn;
    }

    public static DataTable ExecuteStoredProcedure(string spName, params SqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        conn.Open();
        using var cmd = new SqlCommand(spName, conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddRange(parameters);
        using var adapter = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        adapter.Fill(dt);
        return dt;
    }

    public static object? ExecuteScalar(string spName, params SqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        conn.Open();
        using var cmd = new SqlCommand(spName, conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddRange(parameters);
        var result = cmd.ExecuteScalar();
        return result == DBNull.Value ? null : result;
    }

    public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        conn.Open();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteNonQuery();
    }

    public static int ExecuteNonQuerySp(string spName, params SqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        conn.Open();
        using var cmd = new SqlCommand(spName, conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteNonQuery();
    }

    public static SqlParameter Param(string name, SqlDbType type, object? value, int size = 0)
    {
        var p = size > 0 ? new SqlParameter(name, type, size) : new SqlParameter(name, type);
        p.Value = value ?? DBNull.Value;
        return p;
    }

    public static int GetUserIdByUsername(string username)
    {
        var result = ExecuteScalar("sp_GetUserIdByUsername",
            Param("@Username", SqlDbType.NVarChar, username, 50));
        return result is int id ? id : 0;
    }
}
