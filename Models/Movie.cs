namespace MovieAPI.Models;

public class Movie
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<MovieCategory> MovieCategories { get; set; } = new List<MovieCategory>();
    public ICollection<MovieSession> Sessions { get; set; } = new List<MovieSession>();
}
