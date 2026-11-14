using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.DTOs.Reservations;
using MovieAPI.Services;

namespace MovieAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/reservations")]
public sealed class ReservationsController(IReservationService reservationService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReservationResponse>> Create(
        [FromBody] CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized();
        }

        try
        {
            var reservation = await reservationService.CreateAsync(
                userId,
                request,
                cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
        }
        catch (ReservationCreationException exception)
        {
            var (statusCode, title) = exception.Failure switch
            {
                ReservationCreationFailure.InvalidRequest =>
                    (StatusCodes.Status400BadRequest, "Invalid reservation request"),
                ReservationCreationFailure.SessionNotFound =>
                    (StatusCodes.Status404NotFound, "Movie session not found"),
                ReservationCreationFailure.Conflict =>
                    (StatusCodes.Status409Conflict, "Reservation conflict"),
                _ => throw new InvalidOperationException("Unknown reservation creation failure.")
            };

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = exception.Message
            };

            return statusCode switch
            {
                StatusCodes.Status400BadRequest => BadRequest(problem),
                StatusCodes.Status404NotFound => NotFound(problem),
                _ => Conflict(problem)
            };
        }
    }

    [HttpGet("my")]
    [ProducesResponseType<IReadOnlyList<ReservationResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<ReservationResponse>>> GetMyReservations(
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized();
        }

        var reservations = await reservationService.GetMyReservationsAsync(userId, cancellationToken);
        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReservationResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized();
        }

        var reservation = await reservationService.GetByIdAsync(id, userId, cancellationToken);
        return reservation is null
            ? NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Reservation not found",
                Detail = "The reservation does not exist or does not belong to the current user."
            })
            : Ok(reservation);
    }

    [HttpPut("{id:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Cancel(
        int id,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized();
        }

        try
        {
            var cancelled = await reservationService.CancelAsync(id, userId, cancellationToken);
            if (!cancelled)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Reservation not found",
                    Detail = "The reservation does not exist or does not belong to the current user."
                });
            }

            return NoContent();
        }
        catch (ReservationCancellationException exception)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Reservation cannot be cancelled",
                Detail = exception.Message
            });
        }
    }
}
