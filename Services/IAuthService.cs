using MovieAPI.DTOs.Auth;

namespace MovieAPI.Services;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(CreateUserRequest request, CancellationToken cancellationToken);
    Task<AuthResponse?> LoginAsync(LoginUserRequest request, CancellationToken cancellationToken);
    Task<UserProfileResponse?> GetProfileAsync(int userId, CancellationToken cancellationToken);
}
