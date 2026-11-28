using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.DTOs.Sessions;
using MovieAPI.Services;

namespace MovieAPI.Controllers;

[ApiController]
[Route("api/sessions")]
public sealed class SessionController(ISessionService sessionService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<SessionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<SessionResponse>>> GetSessions(
        [FromQuery] int? movieId,
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        var sessions = await sessionService.GetSessionsAsync(movieId, date, cancellationToken);
        return Ok(sessions);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SessionResponse>> GetSessionById(
        int id,
        CancellationToken cancellationToken)
    {
        var session = await sessionService.GetSessionByIdAsync(id, cancellationToken);

        return session is null ? NotFound() : Ok(session);
    }

    [HttpGet("{sessionId:int}/occupied-seats")]
    [ProducesResponseType<List<int>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<int>>> GetOccupiedSeatIds(
        int sessionId,
        CancellationToken cancellationToken)
    {
        var seatIds = await sessionService.GetOccupiedSeatIdsAsync(sessionId, cancellationToken);

        return Ok(seatIds);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SessionResponse>> CreateSession(
        [FromBody] SessionRequest request,
        CancellationToken cancellationToken)
    {
        var session = await sessionService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetSessionById), new { id = session.Id }, session);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SessionResponse>> UpdateSession(
        int id,
        [FromBody] SessionRequest request,
        CancellationToken cancellationToken)
    {
        var session = await sessionService.UpdateAsync(id, request, cancellationToken);
        return session is null ? NotFound() : Ok(session);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteSession(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await sessionService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
        catch (SessionDeletionException exception)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Session cannot be deleted",
                Detail = exception.Message
            });
        }
    }
}
