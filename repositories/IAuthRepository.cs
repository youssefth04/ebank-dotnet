using ebank.entities;

namespace ebank.repositories
{
    public interface IAuthRepository
    
        {
        Task<AuthUser> GetUserByEmailAsync(string email);
        Task<AuthUser> GetUserByIdAsync(string id);
        Task<AuthUser> CreateUserAsync(AuthUser user, string password);
        Task UpdateUserAsync(AuthUser user);
        Task<bool> ValidateUserCredentialsAsync(string email, string password);
    
}
}
