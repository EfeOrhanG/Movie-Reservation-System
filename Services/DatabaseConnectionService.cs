using MySqlConnector;

namespace MovieAPI.Services;

public class DatabaseConnectionService(
    IConfiguration configuration,
    ILogger<DatabaseConnectionService> logger) : IDatabaseConnectionService
{
    public async Task<bool> CanConnectAsync(CancellationToken cancellationToken)
    {
        var connectionString = configuration.GetConnectionString("MovieDatabase")
            ?? throw new InvalidOperationException("Connection string 'MovieDatabase' is not configured.");

        await using var connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync(cancellationToken);
            return true;
        }
        catch (MySqlException exception)
        {
            logger.LogWarning(
                "MySQL connection test failed with error code {ErrorCode}.",
                exception.Number);
            return false;
        }
    }
}
