namespace PersonAccountAPI.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public int PersonId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public int StatusId { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime CreatedDate { get; set; }
        
        // Navigation properties
        public Person? Person { get; set; }
        public Status? Status { get; set; }
        public ICollection<Transaction>? Transactions { get; set; }
    }
}