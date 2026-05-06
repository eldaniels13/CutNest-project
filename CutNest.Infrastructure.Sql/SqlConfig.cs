using Microsoft.Extensions.Configuration;

namespace CutNest.Infrastructure.Sql;

internal static class SqlConfig
{
    private const string Key = "CutNest:SqlConnectionString";

    private static readonly Lazy<IConfiguration> _config = new(BuildConfig);

    public static string ConnectionString =>
        _config.Value[Key]
        ?? throw new InvalidOperationException(
            $"SQL connection string not configured. " +
            $"Set it via User Secrets (key: \"{Key}\") or environment variable " +
            $"CUTNEST__SQLCONNECTIONSTRING.");

    private static IConfiguration BuildConfig() =>
        new ConfigurationBuilder()
            .AddUserSecrets<SqlConfig>()
            .AddEnvironmentVariables()
            .Build();
}
