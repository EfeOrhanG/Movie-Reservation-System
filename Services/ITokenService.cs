using MovieAPI.DTOs.Auth;
using MovieAPI.Models;

namespace MovieAPI.Services;

public interface ITokenService
{
    AuthResponse CreateToken(User user);
}
