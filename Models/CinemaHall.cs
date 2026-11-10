namespace MovieAPI.Models;

public class CinemaHall
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }

    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<MovieSession> Sessions { get; set; } = new List<MovieSession>();
}
