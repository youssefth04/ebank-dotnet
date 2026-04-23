using System.Text.Json.Serialization;

namespace ebank.entities.dto
{
    public class BankAccountDto
    {
        public string Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAccountRequest
    {
        [JsonPropertyName("customerId")]
        public string CustomerId { get; set; }  // Maintenant PascalCase avec mapping

        [JsonPropertyName("type")]
        public AccountType Type { get; set; }

        [JsonPropertyName("initialBalance")]
        public decimal? InitialBalance { get; set; }
    }
    public class UpdateAccountRequest
    {
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public AccountStatus Status { get; set; }
        public AccountType Type { get; set; }
        public decimal? InitialBalance { get; set; }
    }

    public class DepositRequest
    {
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

    public class WithdrawRequest
    {
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

    public class TransferRequest
    {
        public string FromAccountId { get; set; }
        public string ToAccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

    public class PaginatedResponse<T>
    {
        public IEnumerable<T> Items { get; set; }
        public int Page { get; set; }
        public int Limit { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasNext { get; set; }
        public bool HasPrevious { get; set; }
    }

    public class TransactionDto
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? RelatedAccountNumber { get; set; }
    }
}
