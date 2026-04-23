using ebank.entities;
using ebank.entities.dto;

namespace ebank.repositories
{
    public interface IEmployeeRepository
    {
        Task<PaginatedResponse<Employee>> GetAllAsync(int page, int limit, string search);
        Task<Employee> GetByIdAsync(string id);
        Task<Employee> GetByEmailAsync(string email);
        Task<Employee> CreateAsync(Employee employee);
        Task<Employee> UpdateAsync(Employee employee);
        Task DeleteAsync(string id);
        Task<bool> EmailExistsAsync(string email, string excludeId = null);
        Task UpdateLastLoginAsync(string id);
    }
}
