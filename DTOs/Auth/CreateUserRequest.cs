using System.ComponentModel.DataAnnotations;

namespace MovieAPI.DTOs.Auth;

/// <summary>Request data for registering a new user.</summary>
public sealed record CreateUserRequest
{
    /// <summary>The user's full name.</summary>
    [Required, StringLength(150, MinimumLength = 1)]
    public required string FullName { get; init; }

    /// <summary>The user's email address.</summary>
    [Required, EmailAddress, StringLength(255)]
    public required string Email { get; init; }

    /// <summary>The user's password; it must contain at least eight characters.</summary>
    [Required, StringLength(128, MinimumLength = 8)]
    public required string Password { get; init; }
}
