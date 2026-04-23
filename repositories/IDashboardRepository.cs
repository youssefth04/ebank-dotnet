using ebank.entities;
using ebank.entities.dto;

namespace ebank.repositories
{
    public interface IDashboardRepository
    {
        Task<int> GetTotalCustomersAsync();
        Task<int> GetTotalAccountsAsync();
        Task<decimal> GetTotalBalanceAsync();
        Task<int> GetActiveEmployeesAsync();
        Task<int> GetCustomersCountBeforeAsync(DateTime date);
        Task<int> GetAccountsCountBeforeAsync(DateTime date);
        Task<decimal> GetBalanceBeforeAsync(DateTime date);
        Task<IEnumerable<RecentTransactionDto>> GetRecentTransactionsAsync(int limit);
        Task<Dictionary<AccountType, int>> GetAccountTypeDistributionAsync();
        Task<List<(DateTime Date, decimal Volume)>> GetTransactionVolumeAsync(int days);
    }
}
