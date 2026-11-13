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
    public Task<ActionResult<ReservationResponse>> Create(
        [FromBody] CreateReservationRequest request,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    [HttpGet("my")]
    [ProducesResponseType<List<ReservationResponse>>(StatusCodes.Status200OK)]
    public Task<ActionResult<List<ReservationResponse>>> GetMyReservations(
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    [HttpGet("{id:int}")]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<ActionResult<ReservationResponse>> GetById(
        int id,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    [HttpPut("{id:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Cancel(
        int id,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
