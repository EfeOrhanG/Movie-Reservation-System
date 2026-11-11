namespace MovieAPI.DTOs.Halls;

/// <summary>Represents a seat in a cinema hall.</summary>
public sealed record SeatResponse(
    int Id,
    int RowNo,
    int SeatNo);
