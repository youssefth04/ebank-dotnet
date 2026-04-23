using ebank.entities.dto;

namespace ebank.services
{
    public interface IAccountService
    {
        Task<PaginatedResponse<BankAccountDto>> GetAllAsync(int page, int limit, string search);
        Task<BankAccountDto> GetByIdAsync(string id);
        Task<BankAccountDto> CreateAsync(CreateAccountRequest request);
        Task<BankAccountDto> UpdateAsync(string id, UpdateAccountRequest request);
        Task DeleteAsync(string id);
        Task<BankAccountDto> DepositAsync(string id, DepositRequest request);
        Task<BankAccountDto> WithdrawAsync(string id, WithdrawRequest request);
        Task TransferAsync(TransferRequest request);
        Task<IEnumerable<TransactionDto>> GetAccountTransactionsAsync(string id);
    }

}
