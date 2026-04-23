namespace ebank.entities
{
    public class AuthUser
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string? Avatar { get; set; }
        public string PasswordHash { get; set; } // Added for security
    }
}
