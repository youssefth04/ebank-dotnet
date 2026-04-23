using ebank.entities.dto;
using ebank.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ebank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "ADMIN,MANAGER")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("stats")]
        public async Task<ActionResult<DashboardStatsDto>> GetStats()
        {
            try
            {
                var stats = await _dashboardService.GetStatsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error retrieving dashboard stats: {ex.Message}" });
            }
        }

        [HttpGet("transactions")]
        public async Task<ActionResult<IEnumerable<RecentTransactionDto>>> GetRecentTransactions(
            [FromQuery] int limit = 10)
        {
            try
            {
                var transactions = await _dashboardService.GetRecentTransactionsAsync(limit);
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error retrieving recent transactions: {ex.Message}" });
            }
        }

        [HttpGet("data")]
        public async Task<ActionResult<DashboardDataDto>> GetDashboardData()
        {
            try
            {
                var data = await _dashboardService.GetDashboardDataAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error retrieving dashboard data: {ex.Message}" });
            }
        }

        [HttpGet("charts/account-distribution")]
        public async Task<ActionResult<ChartDataDto>> GetAccountDistribution()
        {
            try
            {
                var data = await _dashboardService.GetAccountTypeDistributionAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error retrieving account distribution: {ex.Message}" });
            }
        }

        [HttpGet("charts/transaction-volume")]
        public async Task<ActionResult<ChartDataDto>> GetTransactionVolume(
            [FromQuery] int days = 7)
        {
            try
            {
                var data = await _dashboardService.GetTransactionVolumeAsync(days);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error retrieving transaction volume: {ex.Message}" });
            }
        }

        [HttpGet("growth/customers")]
        public async Task<ActionResult<GrowthMetricDto>> GetCustomerGrowth()
        {
            try
            {
                var growth = await _dashboardService.GetCustomerGrowthAsync();
                return Ok(growth);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error retrieving customer growth: {ex.Message}" });
            }
        }
    }
}
