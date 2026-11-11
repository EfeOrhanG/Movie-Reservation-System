using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieAPI.Data;
using MovieAPI.DTOs.Halls;

namespace MovieAPI.Controllers;

[ApiController]
[Route("api/halls")]
public sealed class HallsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<HallResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<HallResponse>>> GetHalls(CancellationToken cancellationToken)
    {
        var halls = await dbContext.CinemaHalls
            .AsNoTracking()
            .OrderBy(hall => hall.Id)
            .Select(hall => new HallResponse(hall.Id, hall.Name, hall.Capacity))
            .ToListAsync(cancellationToken);

        return Ok(halls);
    }

    [HttpGet("{id:int}/seats")]
    [ProducesResponseType<List<SeatResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<SeatResponse>>> GetSeats(
        int id,
        CancellationToken cancellationToken)
    {
        var seats = await dbContext.Seats
            .AsNoTracking()
            .Where(seat => seat.HallId == id)
            .OrderBy(seat => seat.RowNo)
            .ThenBy(seat => seat.SeatNo)
            .Select(seat => new SeatResponse(seat.Id, seat.RowNo, seat.SeatNo))
            .ToListAsync(cancellationToken);

        return Ok(seats);
    }
}
