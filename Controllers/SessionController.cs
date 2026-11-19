using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieAPI.Data;
using MovieAPI.DTOs.Sessions;

namespace MovieAPI.Controllers;

[ApiController]
[Route("api/sessions")]
public sealed class SessionController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<SessionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<SessionResponse>>> GetSessions(
        [FromQuery] int? movieId,
        [FromQuery] DateOnly? date,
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

        var result = await sessions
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

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SessionResponse>> GetSessionById(
        int id,
        CancellationToken cancellationToken)
    {
        var session = await dbContext.MovieSessions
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

        return session is null ? NotFound() : Ok(session);
    }

    [HttpGet("{sessionId:int}/occupied-seats")]
    [ProducesResponseType<List<int>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<int>>> GetOccupiedSeatIds(
        int sessionId,
        CancellationToken cancellationToken)
    {
        var seatIds = await dbContext.ReservationDetails
            .AsNoTracking()
            .Where(detail => detail.Reservation.MovieSessionId == sessionId)
            .Where(detail => detail.Reservation.Status == "Active")
            .Select(detail => detail.SeatId)
            .Distinct()
            .OrderBy(seatId => seatId)
            .ToListAsync(cancellationToken);

        return Ok(seatIds); 
    }
}
