using ebank.entities;
using ebank.entities.dto;
using ebank.repositories;

namespace ebank.services.impl
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IAccountRepository _accountRepository;

        public CustomerService(ICustomerRepository customerRepository, IAccountRepository accountRepository)
        {
            _customerRepository = customerRepository;
            _accountRepository = accountRepository;
        }

        public async Task<PaginatedResponse<CustomerDto>> GetAllAsync(int page, int limit, string search)
        {
            var result = await _customerRepository.GetAllAsync(page, limit, search);

            return new PaginatedResponse<CustomerDto>
            {
                Items = result.Items.Select(c => MapToDto(c)),
                Page = result.Page,
                Limit = result.Limit,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                HasNext = result.HasNext,
                HasPrevious = result.HasPrevious
            };
        }

        public async Task<CustomerDto> GetByIdAsync(string id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                throw new KeyNotFoundException($"Customer with ID {id} not found");

            return MapToDto(customer);
        }

        public async Task<CustomerDto> CreateAsync(CreateCustomerRequest request)
        {
            // Vérifier si l'email existe déjà
            var existingCustomer = await _customerRepository.GetByEmailAsync(request.Email);
            if (existingCustomer != null)
                throw new InvalidOperationException($"Customer with email {request.Email} already exists");

            var customer = new Customer
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                Address = request.Address
            };

            var created = await _customerRepository.CreateAsync(customer);
            return MapToDto(created);
        }

        public async Task<CustomerDto> UpdateAsync(string id, UpdateCustomerRequest request)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                throw new KeyNotFoundException($"Customer with ID {id} not found");

            // Vérifier si le nouvel email est déjà utilisé par un autre client
            if (!string.IsNullOrEmpty(request.Email) && request.Email != customer.Email)
            {
                var emailExists = await _customerRepository.EmailExistsAsync(request.Email, id);
                if (emailExists)
                    throw new InvalidOperationException($"Customer with email {request.Email} already exists");
            }

            // Mise à jour des champs
            if (!string.IsNullOrEmpty(request.FirstName))
                customer.FirstName = request.FirstName;

            if (!string.IsNullOrEmpty(request.LastName))
                customer.LastName = request.LastName;

            if (!string.IsNullOrEmpty(request.Email))
                customer.Email = request.Email;

            if (!string.IsNullOrEmpty(request.Phone))
                customer.Phone = request.Phone;

            if (!string.IsNullOrEmpty(request.Address))
                customer.Address = request.Address;

            var updated = await _customerRepository.UpdateAsync(customer);
            return MapToDto(updated);
        }

        public async Task DeleteAsync(string id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                throw new KeyNotFoundException($"Customer with ID {id} not found");

            // Vérifier si le client a des comptes avec solde
            if (customer.Accounts != null && customer.Accounts.Any(a => a.Balance > 0))
            {
                throw new InvalidOperationException("Cannot delete customer with accounts having balance");
            }

            await _customerRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<BankAccountDto>> GetCustomerAccountsAsync(string id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                throw new KeyNotFoundException($"Customer with ID {id} not found");

            var accounts = await _customerRepository.GetCustomerAccountsAsync(id);
            return accounts.Select(a => MapAccountToDto(a));
        }

        public async Task<CustomerAccountsDto> GetCustomerWithAccountsAsync(string id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                throw new KeyNotFoundException($"Customer with ID {id} not found");

            return new CustomerAccountsDto
            {
                CustomerId = customer.Id,
                CustomerName = customer.FullName,
                Accounts = customer.Accounts?.Select(a => MapAccountToDto(a)) ?? new List<BankAccountDto>()
            };
        }

        private CustomerDto MapToDto(Customer customer)
        {
            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                FullName = customer.FullName,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
                CreatedAt = customer.CreatedAt,
                AccountsCount = customer.Accounts?.Count ?? 0,
                TotalBalance = customer.Accounts?.Sum(a => a.Balance) ?? 0
            };
        }

        private BankAccountDto MapAccountToDto(BankAccount account)
        {
            return new BankAccountDto
            {
                Id = account.Id,
                AccountNumber = account.AccountNumber,
                Balance = account.Balance,
                Type = account.Type.ToString(),
                Status = account.Status.ToString(),
                CustomerId = account.CustomerId,
                CustomerName = account.CustomerName,
                CreatedAt = account.CreatedAt
            };
        }
    }
}
