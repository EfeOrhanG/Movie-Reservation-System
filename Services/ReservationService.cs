using Microsoft.EntityFrameworkCore;
using MovieAPI.Data;
using MovieAPI.DTOs.Reservations;
using MovieAPI.Models;

namespace MovieAPI.Services;

public sealed class ReservationService(AppDbContext dbContext) : IReservationService
{
    private const string ActiveStatus = "Active";
    private const string CancelledStatus = "Cancelled";

    public async Task<ReservationResponse> CreateAsync(
        int userId,
        CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null
            || userId <= 0
            || request.MovieSessionId <= 0
            || request.SeatIds is null
            || request.SeatIds.Count == 0
            || request.SeatIds.Any(seatId => seatId <= 0)
            || request.SeatIds.Distinct().Count() != request.SeatIds.Count)
        {
            throw new ReservationCreationException(
                ReservationCreationFailure.InvalidRequest,
                "The request must contain a valid session and distinct seat IDs.");
        }

        var seatIds = request.SeatIds.ToArray();
        var now = DateTime.UtcNow;
        var session = await dbContext.MovieSessions
            .AsNoTracking()
            .SingleOrDefaultAsync(
                candidate => candidate.Id == request.MovieSessionId && !candidate.Movie.IsDeleted,
                cancellationToken);

        if (session is null)
        {
            throw new ReservationCreationException(
                ReservationCreationFailure.SessionNotFound,
                "The requested movie session does not exist.");
        }

        if (session.EndTime <= now)
        {
            throw new ReservationCreationException(
                ReservationCreationFailure.Conflict,
                "Reservations cannot be created after the movie session has ended.");
        }

        await EnsureSeatsAvailableAsync(
            session,
            seatIds,
            now,
            cancellationToken);

        var reservation = new Reservation
        {
            UserId = userId,
            MovieSessionId = session.Id,
            ReservationDate = now,
            Status = ActiveStatus,
            Details = seatIds
                .Select(seatId => new ReservationDetail { SeatId = seatId })
                .ToList()
        };

        dbContext.Reservations.Add(reservation);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new ReservationResponse(
            reservation.Id,
            reservation.MovieSessionId,
            new DateTimeOffset(now, TimeSpan.Zero),
            reservation.Status,
            seatIds);
    }

    private async Task EnsureSeatsAvailableAsync(
        MovieSession session,
        IReadOnlyCollection<int> seatIds,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var requestedSeats = await dbContext.Seats
            .AsNoTracking()
            .Where(seat => seatIds.Contains(seat.Id))
            .Select(seat => new { seat.Id, seat.HallId })
            .ToListAsync(cancellationToken);

        if (requestedSeats.Count != seatIds.Count
            || requestedSeats.Any(seat => seat.HallId != session.HallId))
        {
            throw new ReservationCreationException(
                ReservationCreationFailure.InvalidRequest,
                "Every requested seat must exist and belong to the movie session's hall.");
        }

        var unavailableSeatIds = await dbContext.ReservationDetails
            .AsNoTracking()
            .Where(detail =>
                seatIds.Contains(detail.SeatId)
                && detail.Reservation.MovieSessionId == session.Id
                && detail.Reservation.Status == ActiveStatus
                && detail.Reservation.MovieSession.EndTime > now)
            .Select(detail => detail.SeatId)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (unavailableSeatIds.Count > 0)
        {
            throw new ReservationCreationException(
                ReservationCreationFailure.Conflict,
                $"These seats are already reserved: {string.Join(", ", unavailableSeatIds)}.");
        }
    }

    public Task<IReadOnlyList<ReservationResponse>> GetMyReservationsAsync(
        int userId,
        CancellationToken cancellationToken) =>
        GetReservationsForUserAsync(userId, cancellationToken);

    private async Task<IReadOnlyList<ReservationResponse>> GetReservationsForUserAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var reservations = await dbContext.Reservations
            .AsNoTracking()
            .Include(reservation => reservation.Details)
            .Where(reservation => reservation.UserId == userId)
            .OrderByDescending(reservation => reservation.ReservationDate)
            .ToListAsync(cancellationToken);

        return reservations.Select(MapReservation).ToArray();
    }

    public async Task<ReservationResponse?> GetByIdAsync(
        int reservationId,
        int userId,
        CancellationToken cancellationToken)
    {
        var reservation = await dbContext.Reservations
            .AsNoTracking()
            .Include(candidate => candidate.Details)
            .SingleOrDefaultAsync(
                candidate => candidate.Id == reservationId && candidate.UserId == userId,
                cancellationToken);

        return reservation is null ? null : MapReservation(reservation);
    }

    public async Task<bool> CancelAsync(
        int reservationId,
        int userId,
        CancellationToken cancellationToken)
    {
        var reservation = await dbContext.Reservations
            .Include(candidate => candidate.MovieSession)
            .SingleOrDefaultAsync(
                candidate => candidate.Id == reservationId && candidate.UserId == userId,
                cancellationToken);

        if (reservation is null)
        {
            return false;
        }

        if (reservation.Status != ActiveStatus)
        {
            throw new ReservationCancellationException(
                "Only active reservations can be cancelled.");
        }

        if (reservation.MovieSession.StartTime < DateTime.UtcNow.AddHours(1))
        {
            throw new ReservationCancellationException(
                "Reservations can only be cancelled at least one hour before the session starts.");
        }

        reservation.Status = CancelledStatus;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ReservationResponse MapReservation(Reservation reservation) =>
        new(
            reservation.Id,
            reservation.MovieSessionId,
            new DateTimeOffset(reservation.ReservationDate, TimeSpan.Zero),
            reservation.Status,
            reservation.Details
                .Select(detail => detail.SeatId)
                .OrderBy(seatId => seatId)
                .ToArray());
}
