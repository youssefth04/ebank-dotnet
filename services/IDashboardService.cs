using ebank.entities.dto;

namespace ebank.services
{
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetStatsAsync();
        Task<IEnumerable<RecentTransactionDto>> GetRecentTransactionsAsync(int limit = 10);
        Task<DashboardDataDto> GetDashboardDataAsync();
        Task<ChartDataDto> GetAccountTypeDistributionAsync();
        Task<ChartDataDto> GetTransactionVolumeAsync(int days = 7);
        Task<GrowthMetricDto> GetCustomerGrowthAsync();
    }
}
