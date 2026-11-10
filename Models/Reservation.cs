namespace MovieAPI.Models;

public class Reservation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int MovieSessionId { get; set; }
    public DateTime ReservationDate { get; set; }
    public string Status { get; set; } = string.Empty;

    public User User { get; set; } = null!;
    public MovieSession MovieSession { get; set; } = null!;
    public ICollection<ReservationDetail> Details { get; set; } = new List<ReservationDetail>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
