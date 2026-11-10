namespace MovieAPI.Models;

public class MovieSession
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int HallId { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }

    public Movie Movie { get; set; } = null!;
    public CinemaHall Hall { get; set; } = null!;
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
