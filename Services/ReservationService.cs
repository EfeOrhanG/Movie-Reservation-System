using MovieAPI.DTOs.Reservations;

namespace MovieAPI.Services;

public sealed class ReservationService : IReservationService
{
    public Task<ReservationResponse> CreateAsync(
        int userId,
        CreateReservationRequest request,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<IReadOnlyList<ReservationResponse>> GetMyReservationsAsync(
        int userId,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<ReservationResponse?> GetByIdAsync(
        int reservationId,
        int userId,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<bool> CancelAsync(
        int reservationId,
        int userId,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
