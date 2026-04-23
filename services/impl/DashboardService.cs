using ebank.entities;
using ebank.entities.dto;
using ebank.infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ebank.services.impl
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetStatsAsync()
        {
            var now = DateTime.UtcNow;
            var lastMonth = now.AddMonths(-1);

            // Statistiques actuelles
            var totalCustomers = await _context.Customers.CountAsync();
            var totalAccounts = await _context.Accounts.CountAsync();
            var totalBalance = await _context.Accounts.SumAsync(a => a.Balance);
            var activeEmployees = await _context.Employees.CountAsync(e => e.Status == EmployeeStatus.ACTIVE);

            // Statistiques du mois précédent
            var previousCustomers = await _context.Customers
                .CountAsync(c => c.CreatedAt < lastMonth);

            var previousAccounts = await _context.Accounts
                .CountAsync(a => a.CreatedAt < lastMonth);

            var previousBalance = await _context.Accounts
                .Where(a => a.CreatedAt < lastMonth)
                .SumAsync(a => a.Balance);

            var previousEmployees = await _context.Employees
                .CountAsync(e => e.CreatedAt < lastMonth && e.Status == EmployeeStatus.ACTIVE);

            // Transactions du jour
            var today = DateTime.UtcNow.Date;
            var todayTransactions = await _context.Transactions
                .CountAsync(t => t.CreatedAt >= today);

            var todayVolume = await _context.Transactions
                .Where(t => t.CreatedAt >= today)
                .SumAsync(t => t.Amount);

            // Comptes par statut
            var activeAccounts = await _context.Accounts
                .CountAsync(a => a.Status == AccountStatus.ACTIVE);
            var suspendedAccounts = await _context.Accounts
                .CountAsync(a => a.Status == AccountStatus.SUSPENDED);

            return new DashboardStatsDto
            {
                TotalCustomers = totalCustomers,
                TotalAccounts = totalAccounts,
                TotalBalance = totalBalance,
                ActiveEmployees = activeEmployees,

                CustomerGrowth = CalculateGrowth(previousCustomers, totalCustomers),
                AccountGrowth = CalculateGrowth(previousAccounts, totalAccounts),
                BalanceGrowth = CalculateGrowth(previousBalance, totalBalance),
                EmployeeGrowth = CalculateGrowth(previousEmployees, activeEmployees),

                ActiveAccounts = activeAccounts,
                SuspendedAccounts = suspendedAccounts,
                TodayTransactions = todayTransactions,
                TodayVolume = todayVolume
            };
        }

        public async Task<IEnumerable<RecentTransactionDto>> GetRecentTransactionsAsync(int limit = 10)
        {
            var transactions = await _context.Transactions
                .Include(t => t.Account)
                .OrderByDescending(t => t.CreatedAt)
                .Take(limit)
                .ToListAsync();

            var result = new List<RecentTransactionDto>();

            foreach (var transaction in transactions)
            {
                var account = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.Id == transaction.AccountId);

                var customer = account != null
                    ? await _context.Customers.FirstOrDefaultAsync(c => c.Id == account.CustomerId)
                    : null;

                result.Add(new RecentTransactionDto
                {
                    Id = transaction.Id,
                    Type = transaction.TransactionType,
                    Amount = transaction.Amount,
                    AccountNumber = account?.AccountNumber ?? "N/A",
                    CustomerName = customer != null
                        ? $"{customer.FirstName} {customer.LastName}"
                        : account?.CustomerName ?? "Unknown",
                    Description = transaction.Description,
                    CreatedAt = transaction.CreatedAt,
                    Status = "SUCCESS" // Par défaut, vous pouvez ajouter une colonne Status si nécessaire
                });
            }

            return result;
        }

        public async Task<DashboardDataDto> GetDashboardDataAsync()
        {
            return new DashboardDataDto
            {
                Stats = await GetStatsAsync(),
                RecentTransactions = await GetRecentTransactionsAsync(10),
                AccountDistribution = await GetAccountTypeDistributionAsync(),
                TransactionVolume = await GetTransactionVolumeAsync(7)
            };
        }

        public async Task<ChartDataDto> GetAccountTypeDistributionAsync()
        {
            var currentAccounts = await _context.Accounts
                .CountAsync(a => a.Type == AccountType.CURRENT);

            var savingAccounts = await _context.Accounts
                .CountAsync(a => a.Type == AccountType.SAVING);

            return new ChartDataDto
            {
                Labels = new[] { "Current Accounts", "Saving Accounts" },
                Data = new[] { (decimal)currentAccounts, (decimal)savingAccounts }
            };
        }

        public async Task<ChartDataDto> GetTransactionVolumeAsync(int days = 7)
        {
            var labels = new List<string>();
            var data = new List<decimal>();

            var endDate = DateTime.UtcNow.Date;
            var startDate = endDate.AddDays(-days + 1);

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                labels.Add(date.ToString("dd/MM"));

                var volume = await _context.Transactions
                    .Where(t => t.CreatedAt.Date == date)
                    .SumAsync(t => t.Amount);

                data.Add(volume);
            }

            return new ChartDataDto
            {
                Labels = labels.ToArray(),
                Data = data.ToArray()
            };
        }

        public async Task<GrowthMetricDto> GetCustomerGrowthAsync()
        {
            var now = DateTime.UtcNow;
            var lastMonth = now.AddMonths(-1);

            var current = await _context.Customers.CountAsync();
            var previous = await _context.Customers
                .CountAsync(c => c.CreatedAt < lastMonth);

            return new GrowthMetricDto
            {
                Current = current,
                Previous = previous,
                Growth = CalculateGrowth(previous, current)
            };
        }

        private double CalculateGrowth(decimal previous, decimal current)
        {
            if (previous == 0) return current > 0 ? 100 : 0;
            return Math.Round((double)((current - previous) / previous * 100), 2);
        }

        private double CalculateGrowth(int previous, int current)
        {
            if (previous == 0) return current > 0 ? 100 : 0;
            return Math.Round(((double)current - previous) / previous * 100, 2);
        }
    }
  }