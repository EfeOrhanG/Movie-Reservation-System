namespace MovieAPI.Services;

public enum ReservationCreationFailure
{
    InvalidRequest,
    SessionNotFound,
    Conflict
}

public sealed class ReservationCreationException(
    ReservationCreationFailure failure,
    string message) : Exception(message)
{
    public ReservationCreationFailure Failure { get; } = failure;
}
