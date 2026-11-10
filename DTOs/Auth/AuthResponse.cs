namespace MovieAPI.DTOs.Auth;

/// <summary>Authentication token and the profile associated with it.</summary>
public sealed record AuthResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAt,
    UserProfileResponse User);
