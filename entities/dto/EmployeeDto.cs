namespace ebank.entities.dto
{
    public class EmployeeDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public string? Department { get; set; }
        public string? Phone { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }

    public class CreateEmployeeRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public EmployeeRole Role { get; set; }
        public string Password { get; set; }
        public string? Phone { get; set; }
        public string? Department { get; set; }
    }

    public class UpdateEmployeeRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public EmployeeRole? Role { get; set; }
        public EmployeeStatus? Status { get; set; }
        public string? Password { get; set; }
        public string? Phone { get; set; }
        public string? Department { get; set; }
    }

    public class EmployeeLoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class EmployeeAuthResponse
    {
        public string Token { get; set; }
        public EmployeeDto Employee { get; set; }
    }
}
