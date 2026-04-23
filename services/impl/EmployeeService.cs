using ebank.entities;
using ebank.entities.dto;
using ebank.infrastructure;
using ebank.repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ebank.services.impl
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IConfiguration _configuration;

        public EmployeeService(IEmployeeRepository employeeRepository, IConfiguration configuration)
        {
            _employeeRepository = employeeRepository;
            _configuration = configuration;
        }

        public async Task<PaginatedResponse<EmployeeDto>> GetAllAsync(int page, int limit, string search)
        {
            var result = await _employeeRepository.GetAllAsync(page, limit, search);

            return new PaginatedResponse<EmployeeDto>
            {
                Items = result.Items.Select(MapToDto),
                Page = result.Page,
                Limit = result.Limit,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                HasNext = result.HasNext,
                HasPrevious = result.HasPrevious
            };
        }

        public async Task<EmployeeDto> GetByIdAsync(string id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {id} not found");

            return MapToDto(employee);
        }

        public async Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request)
        {
            var existingEmployee = await _employeeRepository.GetByEmailAsync(request.Email);
            if (existingEmployee != null)
                throw new InvalidOperationException($"Employee with email {request.Email} already exists");

            var employee = new Employee
            {
                Name = request.Name,
                Email = request.Email,
                Role = request.Role,
                Department = request.Department,
                Phone = request.Phone,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            var created = await _employeeRepository.CreateAsync(employee);
            return MapToDto(created);
        }

        public async Task<EmployeeDto> UpdateAsync(string id, UpdateEmployeeRequest request)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {id} not found");

            if (!string.IsNullOrEmpty(request.Email) && request.Email != employee.Email)
            {
                var emailExists = await _employeeRepository.EmailExistsAsync(request.Email, id);
                if (emailExists)
                    throw new InvalidOperationException($"Employee with email {request.Email} already exists");
            }

            if (!string.IsNullOrEmpty(request.Name))
                employee.Name = request.Name;

            if (!string.IsNullOrEmpty(request.Email))
                employee.Email = request.Email;

            if (request.Role.HasValue)
                employee.Role = request.Role.Value;

            if (request.Status.HasValue)
                employee.Status = request.Status.Value;

            if (!string.IsNullOrEmpty(request.Phone))
                employee.Phone = request.Phone;

            if (!string.IsNullOrEmpty(request.Department))
                employee.Department = request.Department;

            if (!string.IsNullOrEmpty(request.Password))
                employee.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var updated = await _employeeRepository.UpdateAsync(employee);
            return MapToDto(updated);
        }

        public async Task DeleteAsync(string id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {id} not found");

            if (employee.Role == EmployeeRole.ADMIN)
            {
                var adminCount = await _context.Employees.CountAsync(e => e.Role == EmployeeRole.ADMIN && e.Status == EmployeeStatus.ACTIVE);
                if (adminCount <= 1)
                    throw new InvalidOperationException("Cannot delete the last active administrator");
            }

            await _employeeRepository.DeleteAsync(id);
        }

        public async Task<EmployeeAuthResponse> LoginAsync(EmployeeLoginRequest request)
        {
            var employee = await _employeeRepository.GetByEmailAsync(request.Email);

            if (employee == null)
                throw new UnauthorizedAccessException("Invalid email or password");

            if (employee.Status != EmployeeStatus.ACTIVE)
                throw new UnauthorizedAccessException("Account is not active");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, employee.PasswordHash))
                throw new UnauthorizedAccessException("Invalid email or password");

            await _employeeRepository.UpdateLastLoginAsync(employee.Id);

            var token = GenerateJwtToken(employee);

            return new EmployeeAuthResponse
            {
                Token = token,
                Employee = MapToDto(employee)
            };
        }

        public async Task ChangePasswordAsync(string id, string oldPassword, string newPassword)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {id} not found");

            if (!BCrypt.Net.BCrypt.Verify(oldPassword, employee.PasswordHash))
                throw new UnauthorizedAccessException("Current password is incorrect");

            employee.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _employeeRepository.UpdateAsync(employee);
        }

        public async Task<EmployeeDto> GetProfileAsync(string id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {id} not found");

            return MapToDto(employee);
        }

        private string GenerateJwtToken(Employee employee)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, employee.Id),
                new Claim(ClaimTypes.Email, employee.Email),
                new Claim(ClaimTypes.Name, employee.Name),
                new Claim(ClaimTypes.Role, employee.Role.ToString()),
                new Claim("department", employee.Department ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private EmployeeDto MapToDto(Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Role = employee.Role.ToString(),
                Status = employee.Status.ToString(),
                Department = employee.Department,
                Phone = employee.Phone,
                CreatedAt = employee.CreatedAt,
                LastLoginAt = employee.LastLoginAt
            };
        }

        private ApplicationDbContext _context;

    }
}
