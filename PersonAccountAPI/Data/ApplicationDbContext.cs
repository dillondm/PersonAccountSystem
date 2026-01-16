using Microsoft.EntityFrameworkCore;
using PersonAccountAPI.Models;

namespace PersonAccountAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        
        public DbSet<User> Users { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Status> Status { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

          
            modelBuilder.Entity<Person>()
                .HasIndex(p => p.IDNumber)
                .IsUnique();

            modelBuilder.Entity<Person>()
                .HasIndex(p => p.Surname);

            
            modelBuilder.Entity<Account>()
                .HasIndex(a => a.AccountNumber)
                .IsUnique();

            modelBuilder.Entity<Account>()
                .Property(a => a.OutstandingBalance)
                .HasColumnType("decimal(18,2)");

            
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");

            
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Person)
                .WithMany(p => p.Accounts)
                .HasForeignKey(a => a.PersonId);

            modelBuilder.Entity<Account>()
                .HasOne(a => a.Status)
                .WithMany(s => s.Accounts)
                .HasForeignKey(a => a.StatusId);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountId);
        }
    }
}