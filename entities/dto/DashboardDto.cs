namespace ebank.entities.dto
{
    public class DashboardStatsDto
    {
        public int TotalCustomers { get; set; }
        public int TotalAccounts { get; set; }
        public decimal TotalBalance { get; set; }
        public int ActiveEmployees { get; set; }

        // Croissance (en pourcentage)
        public double CustomerGrowth { get; set; }
        public double AccountGrowth { get; set; }
        public double BalanceGrowth { get; set; }
        public double EmployeeGrowth { get; set; }

        // Statistiques supplémentaires
        public int ActiveAccounts { get; set; }
        public int SuspendedAccounts { get; set; }
        public int TodayTransactions { get; set; }
        public decimal TodayVolume { get; set; }
    }

    public class RecentTransactionDto
    {
        public string Id { get; set; }
        public string Type { get; set; } // DEPOSIT, WITHDRAWAL, TRANSFER
        public decimal Amount { get; set; }
        public string AccountNumber { get; set; }
        public string CustomerName { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } // SUCCESS, PENDING, FAILED
    }

    public class ChartDataDto
    {
        public string[] Labels { get; set; }
        public decimal[] Data { get; set; }
    }

    public class DashboardDataDto
    {
        public DashboardStatsDto Stats { get; set; }
        public IEnumerable<RecentTransactionDto> RecentTransactions { get; set; }
        public ChartDataDto AccountDistribution { get; set; }
        public ChartDataDto TransactionVolume { get; set; }
    }

    public class GrowthMetricDto
    {
        public int Current { get; set; }
        public int Previous { get; set; }
        public double Growth { get; set; }
    }
}