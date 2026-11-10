using Microsoft.AspNetCore.Mvc;
using MovieAPI.Services;

namespace MovieAPI.Controllers;

[ApiController]
[Route("api/database")]
public class DatabaseController(IDatabaseConnectionService databaseConnectionService) : ControllerBase
{
    [HttpGet("test")]
    public async Task<IActionResult> TestConnection(CancellationToken cancellationToken)
    {
        var canConnect = await databaseConnectionService.CanConnectAsync(cancellationToken);

        if (!canConnect)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                status = "unavailable",
                message = "Could not connect to the database."
            });
        }

        return Ok(new
        {
            status = "connected",
            message = "Database connection succeeded."
        });
    }
}
