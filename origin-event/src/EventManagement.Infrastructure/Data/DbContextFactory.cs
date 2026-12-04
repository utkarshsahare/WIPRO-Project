using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EventManagement.Infrastructure.Data;

/// <summary>
/// Centralises provider selection so the API, migrations and tests all
/// use the same logic: SqlServer by default, Sqlite when configured.
/// </summary>
public static class DatabaseConfig
{
    public const string SqlServerProvider = "SqlServer";
    public const string SqliteProvider = "Sqlite";

    public static DbContextOptionsBuilder UseConfiguredDatabase(
        this DbContextOptionsBuilder options, IConfiguration config)
    {
        var provider = config["Database:Provider"] ?? SqliteProvider; // SQLite = zero-setup local default
        var connStr = config.GetConnectionString(provider)
                      ?? config.GetConnectionString("DefaultConnection")
                      ?? "Data Source=eventmanagement.db";

        return provider switch
        {
            SqlServerProvider => options.UseSqlServer(connStr),
            SqliteProvider => options.UseSqlite(connStr),
            _ => throw new InvalidOperationException($"Unknown Database:Provider '{provider}'")
        };
    }
}
