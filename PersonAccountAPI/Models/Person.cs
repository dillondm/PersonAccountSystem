namespace PersonAccountAPI.Models
{
    public class Person
    {
        public int PersonId { get; set; }
        public string IDNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime CreatedDate { get; set; }
        
       
        public ICollection<Account>? Accounts { get; set; }
    }
}