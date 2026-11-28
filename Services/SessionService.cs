using Microsoft.EntityFrameworkCore;
using MovieAPI.Data;
using MovieAPI.DTOs.Sessions;
using MovieAPI.Models;

namespace MovieAPI.Services;

public sealed class SessionService(AppDbContext dbContext) : ISessionService
{
    public async Task<IReadOnlyList<SessionResponse>> GetSessionsAsync(
        int? movieId,
        DateOnly? date,
        CancellationToken cancellationToken)
    {
        var sessions = dbContext.MovieSessions
            .AsNoTracking()
            .Where(session => !session.Movie.IsDeleted)
            .AsQueryable();

        if (movieId.HasValue)
        {
            sessions = sessions.Where(session => session.MovieId == movieId.Value);
        }

        if (date.HasValue)
        {
            var startOfDay = date.Value.ToDateTime(TimeOnly.MinValue);
            var startOfNextDay = startOfDay.AddDays(1);
            sessions = sessions.Where(session =>
                session.StartTime >= startOfDay && session.StartTime < startOfNextDay);
        }

        return await sessions
            .OrderBy(session => session.StartTime)
            .ThenBy(session => session.Id)
            .Select(session => new SessionResponse(
                session.Id,
                session.MovieId,
                session.Movie.Name,
                session.StartTime,
                session.EndTime,
                session.Price,
                session.HallId,
                session.Hall.Name,
                session.Hall.Capacity))
            .ToListAsync(cancellationToken);
    }

    public async Task<SessionResponse?> GetSessionByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.MovieSessions
            .AsNoTracking()
            .Where(session => session.Id == id && !session.Movie.IsDeleted)
            .Select(session => new SessionResponse(
                session.Id,
                session.MovieId,
                session.Movie.Name,
                session.StartTime,
                session.EndTime,
                session.Price,
                session.HallId,
                session.Hall.Name,
                session.Hall.Capacity))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<int>> GetOccupiedSeatIdsAsync(
        int sessionId,
        CancellationToken cancellationToken)
    {
        return await dbContext.ReservationDetails
            .AsNoTracking()
            .Where(detail => detail.Reservation.MovieSessionId == sessionId)
            .Where(detail => detail.Reservation.Status == "Active")
            .Select(detail => detail.SeatId)
            .Distinct()
            .OrderBy(seatId => seatId)
            .ToListAsync(cancellationToken);
    }

    public async Task<SessionResponse> CreateAsync(
        SessionRequest request,
        CancellationToken cancellationToken)
    {
        var session = new MovieSession
        {
            MovieId = request.MovieId,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            HallId = request.HallId,
            Price = request.Price,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.MovieSessions.Add(session);
        await dbContext.SaveChangesAsync(cancellationToken);

        return await GetSessionByIdAsync(session.Id, cancellationToken)
            ?? throw new InvalidOperationException("The created session could not be retrieved.");
    }

    public async Task<SessionResponse?> UpdateAsync(
        int id,
        SessionRequest request,
        CancellationToken cancellationToken)
    {
        var session = await dbContext.MovieSessions
            .SingleOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
        if (session is null)
        {
            return null;
        }

        session.MovieId = request.MovieId;
        session.StartTime = request.StartTime;
        session.EndTime = request.EndTime;
        session.HallId = request.HallId;
        session.Price = request.Price;

        await dbContext.SaveChangesAsync(cancellationToken);

        return await GetSessionByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var session = await dbContext.MovieSessions
            .SingleOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
        if (session is null)
        {
            return false;
        }

        var hasReservations = await dbContext.Reservations
            .AnyAsync(reservation => reservation.MovieSessionId == id, cancellationToken);
        if (hasReservations)
        {
            throw new SessionDeletionException(
                "The movie session has reservations and cannot be deleted.");
        }

        dbContext.MovieSessions.Remove(session);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
