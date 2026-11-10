namespace MovieAPI.DTOs.Movies;

public sealed record MovieResponse(
    int Id,
    string Name,
    string Description,
    string ImagePath,
    decimal Rate,
    DateTime CreatedAt);
