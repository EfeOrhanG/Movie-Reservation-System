using System.ComponentModel.DataAnnotations;

namespace MovieAPI.DTOs.Movies;

public sealed record MovieRequest
{
    [Required, StringLength(255, MinimumLength = 1)]
    public required string Name { get; init; }

    [Required]
    public required string Description { get; init; }

    public decimal Rate { get; init; }

    public IFormFile? Image { get; init; }

    public List<int> CategoryIds { get; init; } = [];
}
