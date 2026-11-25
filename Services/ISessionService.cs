using MovieAPI.DTOs.Sessions;

namespace MovieAPI.Services;

public interface ISessionService
{
    Task<IReadOnlyList<SessionResponse>> GetSessionsAsync(
        int? movieId,
        DateOnly? date,
        CancellationToken cancellationToken);

    Task<SessionResponse?> GetSessionByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> GetOccupiedSeatIdsAsync(
        int sessionId,
        CancellationToken cancellationToken);

    Task<SessionResponse> CreateAsync(
        SessionRequest request,
        CancellationToken cancellationToken);

    Task<SessionResponse?> UpdateAsync(
        int id,
        SessionRequest request,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
