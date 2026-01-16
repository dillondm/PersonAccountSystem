namespace PersonAccountAPI.Models
{
    public class Status
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
        
        // Navigation property
        public ICollection<Account>? Accounts { get; set; }
    }
}
