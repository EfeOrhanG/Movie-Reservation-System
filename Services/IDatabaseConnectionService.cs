namespace MovieAPI.Services;

public interface IDatabaseConnectionService
{
    Task<bool> CanConnectAsync(CancellationToken cancellationToken);
}
