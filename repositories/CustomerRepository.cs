using ebank.entities;
using ebank.entities.dto;
using ebank.infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ebank.repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PaginatedResponse<Customer>> GetAllAsync(int page, int limit, string search)
        {
            var query = _context.Customers
                .Include(c => c.Accounts)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.FirstName.Contains(search) ||
                    c.LastName.Contains(search) ||
                    c.Email.Contains(search) ||
                    c.Phone.Contains(search));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();

            return new PaginatedResponse<Customer>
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

        public async Task<Customer> GetByIdAsync(string id)
        {
            return await _context.Customers
                .Include(c => c.Accounts)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Customer> GetByEmailAsync(string email)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            customer.Id = Guid.NewGuid().ToString();
            customer.CreatedAt = DateTime.UtcNow;

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return customer;
        }

        public async Task<Customer> UpdateAsync(Customer customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task DeleteAsync(string id)
        {
            var customer = await GetByIdAsync(id);
            if (customer != null)
            {
                // Vérifier si le client a des comptes actifs
                if (customer.Accounts != null && customer.Accounts.Any(a => a.Status == AccountStatus.ACTIVE))
                {
                    throw new InvalidOperationException("Cannot delete customer with active accounts");
                }

                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<BankAccount>> GetCustomerAccountsAsync(string customerId)
        {
            return await _context.Accounts
                .Where(a => a.CustomerId == customerId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> EmailExistsAsync(string email, string excludeId = null)
        {
            if (string.IsNullOrEmpty(excludeId))
            {
                return await _context.Customers.AnyAsync(c => c.Email == email);
            }
            return await _context.Customers.AnyAsync(c => c.Email == email && c.Id != excludeId);
        }
    }
}
