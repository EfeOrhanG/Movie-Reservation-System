using System.ComponentModel.DataAnnotations;

namespace MovieAPI.DTOs.Auth;

/// <summary>Credentials used to authenticate an existing user.</summary>
public sealed record LoginUserRequest
{
    /// <summary>The user's email address.</summary>
    [Required, EmailAddress, StringLength(255)]
    public required string Email { get; init; }

    /// <summary>The user's password.</summary>
    [Required, StringLength(128, MinimumLength = 8)]
    public required string Password { get; init; }
}
