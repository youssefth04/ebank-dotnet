using ebank.entities;
using ebank.entities.dto;
using ebank.infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ebank.repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PaginatedResponse<BankAccount>> GetAllAsync(int page, int limit, string search)
        {
            var query = _context.Accounts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a =>
                    a.AccountNumber.Contains(search) ||
                    a.CustomerName.Contains(search) ||
                    a.CustomerId.Contains(search));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();

            return new PaginatedResponse<BankAccount>
            {
                Items = items,
                Page = page,
                Limit = limit,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)limit),
                HasNext = page < (int)Math.Ceiling(totalCount / (double)limit),
                HasPrevious = page > 1
            };
        }

        public async Task<BankAccount> GetByIdAsync(string id)
        {
            return await _context.Accounts.FindAsync(id);
        }

        public async Task<BankAccount> GetByAccountNumberAsync(string accountNumber)
        {
            return await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
        }

        public async Task<BankAccount> CreateAsync(BankAccount account)
        {
            account.Id = Guid.NewGuid().ToString();
            account.AccountNumber = GenerateAccountNumber();
            account.CreatedAt = DateTime.UtcNow;
            account.Status = AccountStatus.ACTIVE;

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            if (account.Balance > 0)
            {
                var transaction = new Transaction
                {
                    Id = Guid.NewGuid().ToString(),
                    AccountId = account.Id,
                    TransactionType = "DEPOSIT",
                    Amount = account.Balance,
                    BalanceAfter = account.Balance,
                    Description = "Initial deposit",
                    CreatedAt = DateTime.UtcNow
                };
                _context.Transactions.Add(transaction);
                await _context.SaveChangesAsync();
            }

            return account;
        }

        public async Task<BankAccount> UpdateAsync(BankAccount account)
        {
            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();
            return account;
        }

        public async Task DeleteAsync(string id)
        {
            var account = await GetByIdAsync(id);
            if (account != null)
            {
                account.Status = AccountStatus.CLOSED;
                _context.Accounts.Update(account);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> AccountNumberExistsAsync(string accountNumber)
        {
            return await _context.Accounts.AnyAsync(a => a.AccountNumber == accountNumber);
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsAsync(string accountId)
        {
            return await _context.Transactions
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<Transaction> AddTransactionAsync(Transaction transaction)
        {
            transaction.Id = Guid.NewGuid().ToString();
            transaction.CreatedAt = DateTime.UtcNow;

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return transaction;
        }

        private string GenerateAccountNumber()
        {
            var random = new Random();
            var parts = new string[4];
            for (int i = 0; i < 4; i++)
            {
                parts[i] = random.Next(1000, 9999).ToString();
            }
            return string.Join("-", parts);
        }
    }
}
