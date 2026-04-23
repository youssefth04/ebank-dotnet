using ebank.entities.dto;

namespace ebank.services
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task LogoutAsync(string token);
        Task<AuthUserDto> GetMeAsync(string userId);
    }
}
