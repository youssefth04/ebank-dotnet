using ebank.entities;
using ebank.entities.dto;
using ebank.infrastructure;
using Microsoft.EntityFrameworkCore;
namespace ebank.repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PaginatedResponse<Employee>> GetAllAsync(int page, int limit, string search)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.Name.Contains(search) ||
                    e.Email.Contains(search) ||
                    e.Department.Contains(search) ||
                    e.Phone.Contains(search));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(e => e.Name)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();

            return new PaginatedResponse<Employee>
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

        public async Task<Employee> GetByIdAsync(string id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<Employee> GetByEmailAsync(string email)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<Employee> CreateAsync(Employee employee)
        {
            employee.Id = Guid.NewGuid().ToString();
            employee.CreatedAt = DateTime.UtcNow;
            employee.Status = EmployeeStatus.ACTIVE;

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return employee;
        }

        public async Task<Employee> UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task DeleteAsync(string id)
        {
            var employee = await GetByIdAsync(id);
            if (employee != null)
            {
                // Soft delete - changer le statut plutôt que supprimer
                employee.Status = EmployeeStatus.INACTIVE;
                await UpdateAsync(employee);

                // Ou suppression physique :
                // _context.Employees.Remove(employee);
                // await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> EmailExistsAsync(string email, string excludeId = null)
        {
            if (string.IsNullOrEmpty(excludeId))
            {
                return await _context.Employees.AnyAsync(e => e.Email == email);
            }
            return await _context.Employees.AnyAsync(e => e.Email == email && e.Id != excludeId);
        }

        public async Task UpdateLastLoginAsync(string id)
        {
            var employee = await GetByIdAsync(id);
            if (employee != null)
            {
                employee.LastLoginAt = DateTime.UtcNow;
                await UpdateAsync(employee);
            }
        }
    }
}
