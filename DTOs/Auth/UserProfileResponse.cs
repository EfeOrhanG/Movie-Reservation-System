namespace MovieAPI.DTOs.Auth;

/// <summary>Public profile information for the authenticated user.</summary>
public sealed record UserProfileResponse(
    int Id,
    string Email,
    string FullName,
    string Role,
    DateTimeOffset CreatedAt);
