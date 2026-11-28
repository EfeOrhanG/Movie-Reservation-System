namespace MovieAPI.Services;

public sealed class SessionDeletionException(string message) : Exception(message)
{
}
