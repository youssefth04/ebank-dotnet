using ebank.entities;
using ebank.entities.dto;

namespace ebank.repositories
{
    public interface IAccountRepository
    {
        Task<PaginatedResponse<BankAccount>> GetAllAsync(int page, int limit, string search);
        Task<BankAccount> GetByIdAsync(string id);
        Task<BankAccount> GetByAccountNumberAsync(string accountNumber);
        Task<BankAccount> CreateAsync(BankAccount account);
        Task<BankAccount> UpdateAsync(BankAccount account);
        Task DeleteAsync(string id);
        Task<bool> AccountNumberExistsAsync(string accountNumber);
        Task<IEnumerable<Transaction>> GetTransactionsAsync(string accountId);
        Task<Transaction> AddTransactionAsync(Transaction transaction);
    }
}
