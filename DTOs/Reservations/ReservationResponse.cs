namespace MovieAPI.DTOs.Reservations;

/// <summary>Represents a reservation and its selected seats.</summary>
public sealed record ReservationResponse(
    int Id,
    int MovieSessionId,
    DateTimeOffset ReservationDate,
    string Status,
    IReadOnlyList<int> SeatIds);
