using ebank.entities;
using ebank.entities.dto;
using ebank.repositories;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
namespace ebank.services.impl
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IAuthRepository authRepository, IConfiguration configuration)
        {
            _authRepository = authRepository;
            _configuration = configuration;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var isValid = await _authRepository.ValidateUserCredentialsAsync(request.Email, request.Password);

            if (!isValid)
                throw new UnauthorizedAccessException("Invalid credentials");

            var user = await _authRepository.GetUserByEmailAsync(request.Email);
            var token = GenerateJwtToken(user);

            return new AuthResponse
            {
                Token = token,
                User = MapToDto(user)
            };
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _authRepository.GetUserByEmailAsync(request.Email);

            if (existingUser != null)
                throw new InvalidOperationException("User already exists");

            var user = new AuthUser
            {
                Name = request.Name,
                Email = request.Email,
                Role = request.Role
            };

            var createdUser = await _authRepository.CreateUserAsync(user, request.Password);
            var token = GenerateJwtToken(createdUser);

            return new AuthResponse
            {
                Token = token,
                User = MapToDto(createdUser)
            };
        }

        public async Task LogoutAsync(string token)
        {
            await Task.CompletedTask;
        }

        public async Task<AuthUserDto> GetMeAsync(string userId)
        {
            var user = await _authRepository.GetUserByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found");

            return MapToDto(user);
        }

        private string GenerateJwtToken(AuthUser user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.Name),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private AuthUserDto MapToDto(AuthUser user)
        {
            return new AuthUserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Avatar = user.Avatar
            };
        }
    }
}
