using System.ComponentModel.DataAnnotations;

namespace MovieAPI.DTOs.Reservations;

/// <summary>Payload for reserving seats in a movie session.</summary>
public sealed record CreateReservationRequest
{
    [Range(1, int.MaxValue)]
    public required int MovieSessionId { get; init; }

    [Required, MinLength(1)]
    public required List<int> SeatIds { get; init; }
}
