using E_Learning_Platform_API.DTOS;

namespace E_Learning_Platform_API.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<UserDto> GetCurrentUserAsync(int userId);
        string GenerateJwtToken(UserDto user);
    }
}