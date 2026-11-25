using System.ComponentModel.DataAnnotations;

namespace MovieAPI.DTOs.Sessions;

/// <summary>Payload for creating or updating a movie session.</summary>
public sealed record SessionRequest
{
    [Range(1, int.MaxValue)]
    public required int MovieId { get; init; }

    public required DateTime StartTime { get; init; }

    public required DateTime EndTime { get; init; }

    [Range(1, int.MaxValue)]
    public required int HallId { get; init; }

    [Range(1, 999999.99)]
    public required decimal Price { get; init; }
}
