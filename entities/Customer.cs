namespace ebank.entities
{
    public class Customer
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; }

        // Propriété calculée pour le nom complet
        public string FullName => $"{FirstName} {LastName}";

        // Navigation property
        public virtual ICollection<BankAccount> Accounts { get; set; }

    }
}
