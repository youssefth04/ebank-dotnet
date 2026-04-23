using System.Transactions;

namespace ebank.entities
{
    public class Transaction
    {
        public string Id { get; set; }
        public string AccountId { get; set; }
        public string TransactionType { get; set; } // DEPOSIT, WITHDRAWAL, TRANSFER
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public TransactionStatus Status { get; set; }

        public string? RelatedAccountNumber { get; set; } // Pour les transferts

        // Navigation property
        public virtual BankAccount Account { get; set; }
    }
}
