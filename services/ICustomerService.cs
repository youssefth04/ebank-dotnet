using ebank.entities.dto;

namespace ebank.services
{
    public interface ICustomerService
    {
        Task<PaginatedResponse<CustomerDto>> GetAllAsync(int page, int limit, string search);
        Task<CustomerDto> GetByIdAsync(string id);
        Task<CustomerDto> CreateAsync(CreateCustomerRequest request);
        Task<CustomerDto> UpdateAsync(string id, UpdateCustomerRequest request);
        Task DeleteAsync(string id);
        Task<IEnumerable<BankAccountDto>> GetCustomerAccountsAsync(string id);
        Task<CustomerAccountsDto> GetCustomerWithAccountsAsync(string id);
    }
}
