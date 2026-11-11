namespace MovieAPI.DTOs.Categories;

/// <summary>Represents a category returned by the API.</summary>
public sealed record CategoryResponse(
    int Id,
    string Name,
    DateTime CreatedAt);
