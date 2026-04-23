using ebank.entities;
using ebank.entities.dto;
using ebank.repositories;

namespace ebank.services.impl
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICustomerService _customerService;
        public AccountService(IAccountRepository accountRepository , ICustomerService customerService)
        {
            _accountRepository = accountRepository;
            _customerService = customerService;
        }

        public async Task<PaginatedResponse<BankAccountDto>> GetAllAsync(int page, int limit, string search)
        {
            var result = await _accountRepository.GetAllAsync(page, limit, search);

            return new PaginatedResponse<BankAccountDto>
            {
                Items = result.Items.Select(MapToDto),
                Page = result.Page,
                Limit = result.Limit,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                HasNext = result.HasNext,
                HasPrevious = result.HasPrevious
            };
        }

        public async Task<BankAccountDto> GetByIdAsync(string id)
        {
            var account = await _accountRepository.GetByIdAsync(id);
            if (account == null)
                throw new KeyNotFoundException($"Account with ID {id} not found");

            return MapToDto(account);
        }

        public async Task<BankAccountDto> CreateAsync(CreateAccountRequest request)
        {
            System.Console.WriteLine($"CustomerId: {request.CustomerId}");

            var customer = await _customerService.GetByIdAsync(request.CustomerId);

            if (customer == null)
            {
                throw new Exception($"Customer {request.CustomerId} not found");
            }

            var account = new BankAccount
            {
                CustomerId = request.CustomerId,
                CustomerName = $"{customer.FirstName} {customer.LastName}",
                Type = request.Type,
                Balance = request.InitialBalance ?? 0,
                Status = AccountStatus.ACTIVE
            };

            var created = await _accountRepository.CreateAsync(account);
            return MapToDto(created);
        }

        public async Task<BankAccountDto> UpdateAsync(string id, UpdateAccountRequest request)
        {
            var account = await _accountRepository.GetByIdAsync(id);
            if (account == null)
                throw new KeyNotFoundException($"Account with ID {id} not found");

            if (!string.IsNullOrEmpty(request.CustomerName))
                account.CustomerName = request.CustomerName;

            if (request.Status!=null)
                account.Status = request.Status;

            var updated = await _accountRepository.UpdateAsync(account);
            return MapToDto(updated);
        }

        public async Task DeleteAsync(string id)
        {
            var account = await _accountRepository.GetByIdAsync(id);
            if (account == null)
                throw new KeyNotFoundException($"Account with ID {id} not found");

            if (account.Balance > 0)
                throw new InvalidOperationException("Cannot delete account with positive balance");

            await _accountRepository.DeleteAsync(id);
        }

        public async Task<BankAccountDto> DepositAsync(string id, DepositRequest request)
        {
            if (request.Amount <= 0)
                throw new ArgumentException("Deposit amount must be positive");

            var account = await _accountRepository.GetByIdAsync(id);
            if (account == null)
                throw new KeyNotFoundException($"Account with ID {id} not found");

            if (account.Status != AccountStatus.ACTIVE)
                throw new InvalidOperationException("Account is not active");

            account.Balance += request.Amount;

            var transaction = new Transaction
            {
                AccountId = account.Id,
                TransactionType = "DEPOSIT",
                Amount = request.Amount,
                BalanceAfter = account.Balance,
                Description = request.Description ?? "Deposit"
            };

            await _accountRepository.AddTransactionAsync(transaction);
            await _accountRepository.UpdateAsync(account);

            return MapToDto(account);
        }

        public async Task<BankAccountDto> WithdrawAsync(string id, WithdrawRequest request)
        {
            if (request.Amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive");

            var account = await _accountRepository.GetByIdAsync(id);
            if (account == null)
                throw new KeyNotFoundException($"Account with ID {id} not found");

            if (account.Status != AccountStatus.ACTIVE)
                throw new InvalidOperationException("Account is not active");

            if (account.Balance < request.Amount)
                throw new InvalidOperationException("Insufficient funds");

            account.Balance -= request.Amount;

            var transaction = new Transaction
            {
                AccountId = account.Id,
                TransactionType = "WITHDRAWAL",
                Amount = -request.Amount,
                BalanceAfter = account.Balance,
                Description = request.Description ?? "Withdrawal"
            };

            await _accountRepository.AddTransactionAsync(transaction);
            await _accountRepository.UpdateAsync(account);

            return MapToDto(account);
        }

        public async Task TransferAsync(TransferRequest request)
        {
            if (request.Amount <= 0)
                throw new ArgumentException("Transfer amount must be positive");

            var fromAccount = await _accountRepository.GetByIdAsync(request.FromAccountId);
            if (fromAccount == null)
                throw new KeyNotFoundException($"Source account not found");

            var toAccount = await _accountRepository.GetByAccountNumberAsync(request.ToAccountNumber);
            if (toAccount == null)
                throw new KeyNotFoundException($"Destination account not found");

            if (fromAccount.Status != AccountStatus.ACTIVE || toAccount.Status != AccountStatus.ACTIVE)
                throw new InvalidOperationException("One or both accounts are not active");

            if (fromAccount.Balance < request.Amount)
                throw new InvalidOperationException("Insufficient funds for transfer");

            fromAccount.Balance -= request.Amount;
            var debitTransaction = new Transaction
            {
                AccountId = fromAccount.Id,
                TransactionType = "TRANSFER_OUT",
                Amount = -request.Amount,
                BalanceAfter = fromAccount.Balance,
                Description = request.Description ?? $"Transfer to {request.ToAccountNumber}",
                RelatedAccountNumber = request.ToAccountNumber
            };

            toAccount.Balance += request.Amount;
            var creditTransaction = new Transaction
            {
                AccountId = toAccount.Id,
                TransactionType = "TRANSFER_IN",
                Amount = request.Amount,
                BalanceAfter = toAccount.Balance,
                Description = request.Description ?? $"Transfer from {fromAccount.AccountNumber}",
                RelatedAccountNumber = fromAccount.AccountNumber
            };

            await _accountRepository.AddTransactionAsync(debitTransaction);
            await _accountRepository.AddTransactionAsync(creditTransaction);
            await _accountRepository.UpdateAsync(fromAccount);
            await _accountRepository.UpdateAsync(toAccount);
        }

        public async Task<IEnumerable<TransactionDto>> GetAccountTransactionsAsync(string id)
        {
            var account = await _accountRepository.GetByIdAsync(id);
            if (account == null)
                throw new KeyNotFoundException($"Account with ID {id} not found");

            var transactions = await _accountRepository.GetTransactionsAsync(id);
            return transactions.Select(t => new TransactionDto
            {
                Id = t.Id,
                Type = t.TransactionType,
                Amount = t.Amount,
                BalanceAfter = t.BalanceAfter,
                Description = t.Description,
                CreatedAt = t.CreatedAt,
                RelatedAccountNumber = t.RelatedAccountNumber
            });
        }

        private BankAccountDto MapToDto(BankAccount account)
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
