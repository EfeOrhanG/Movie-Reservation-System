namespace MovieAPI.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public ICollection<MovieCategory> MovieCategories { get; set; } = new List<MovieCategory>();
}
