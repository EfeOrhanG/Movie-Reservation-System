using MovieAPI.DTOs.Reservations;

namespace MovieAPI.Services;

public interface IReservationService
{
    Task<ReservationResponse> CreateAsync(
        int userId,
        CreateReservationRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ReservationResponse>> GetMyReservationsAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<ReservationResponse?> GetByIdAsync(
        int reservationId,
        int userId,
        CancellationToken cancellationToken);

    Task<bool> CancelAsync(
        int reservationId,
        int userId,
        CancellationToken cancellationToken);
}
