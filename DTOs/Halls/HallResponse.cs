namespace MovieAPI.DTOs.Halls;

/// <summary>Represents a cinema hall and its seating capacity.</summary>
public sealed record HallResponse(
    int Id,
    string Name,
    int Capacity);
