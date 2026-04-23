using ebank.entities;
using ebank.entities.dto;

namespace ebank.repositories
{
    public interface ICustomerRepository
    {
        Task<PaginatedResponse<Customer>> GetAllAsync(int page, int limit, string search);
        Task<Customer> GetByIdAsync(string id);
        Task<Customer> GetByEmailAsync(string email);
        Task<Customer> CreateAsync(Customer customer);
        Task<Customer> UpdateAsync(Customer customer);
        Task DeleteAsync(string id);
        Task<IEnumerable<BankAccount>> GetCustomerAccountsAsync(string customerId);
        Task<bool> EmailExistsAsync(string email, string excludeId = null);
    }
}
