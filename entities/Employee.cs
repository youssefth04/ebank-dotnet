namespace ebank.entities
{
    public class Employee
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public EmployeeRole Role { get; set; }
        public EmployeeStatus Status { get; set; }
        public string? Department { get; set; }
        public string? Phone { get; set; }
        public DateTime CreatedAt { get; set; }
        public string PasswordHash { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }
}
