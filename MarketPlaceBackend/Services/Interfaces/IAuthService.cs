using MarketPlaceBackend.Models.DTOs.Auth;
using MarketPlaceBackend.Models.DTOs.Users;

namespace MarketPlaceBackend.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    Task<UserDto> GetUserByIdAsync(int id);
}

