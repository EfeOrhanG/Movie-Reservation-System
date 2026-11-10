namespace MovieAPI.Models;

public class Seat
{
    public int Id { get; set; }
    public int HallId { get; set; }
    public int RowNo { get; set; }
    public int SeatNo { get; set; }

    public CinemaHall Hall { get; set; } = null!;
    public ICollection<ReservationDetail> ReservationDetails { get; set; } = new List<ReservationDetail>();
}
