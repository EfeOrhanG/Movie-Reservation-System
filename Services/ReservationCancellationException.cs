namespace MovieAPI.Services;

public sealed class ReservationCancellationException(string message) : Exception(message)
{
}
