namespace MovieAPI.DTOs.Sessions;

/// <summary>Represents a movie session and its movie and cinema hall details.</summary>
public sealed record SessionResponse(
    int Id,
    int MovieId,
    string MovieName,
    DateTime StartTime,
    DateTime EndTime,
    decimal Price,
    int HallId,
    string HallName,
    int HallCapacity);
