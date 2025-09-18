using Microsoft.EntityFrameworkCore;
using Bussinessamnibus.WebApp.Data.Models;

namespace Bussinessamnibus.WebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Lead> Leads { get; set; }
        public DbSet<Opportunity> Opportunities { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<CalendarEvent> CalendarEvents { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Document> Documents { get; set; }

        public DbSet<LedgerAccount> LedgerAccounts { get; set; }
        public DbSet<Payable> Payables { get; set; }
        public DbSet<Receivable> Receivables { get; set; }
        public DbSet<Tax> Taxes { get; set; }
        public DbSet<Budget> Budgets { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<BankTransaction> BankTransactions { get; set; }
        public DbSet<BankReconciliation> BankReconciliations { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure primary keys if not already done by convention
            modelBuilder.Entity<Company>().HasKey(c => c.Id);
            modelBuilder.Entity<Contact>().HasKey(c => c.Id);
            modelBuilder.Entity<Lead>().HasKey(l => l.Id);
            modelBuilder.Entity<Opportunity>().HasKey(o => o.Id);
            modelBuilder.Entity<Activity>().HasKey(a => a.Id);
            modelBuilder.Entity<Account>().HasKey(a => a.Id);
            modelBuilder.Entity<JournalEntry>().HasKey(j => j.Id);
            modelBuilder.Entity<Transaction>().HasKey(t => t.Id);
            modelBuilder.Entity<CalendarEvent>().HasKey(c => c.Id);
            modelBuilder.Entity<Message>().HasKey(m => m.Id);
            modelBuilder.Entity<Document>().HasKey(d => d.Id);

            // Add any other model configurations here (e.g., relationships, indexes)
            // For example, if Company has many Contacts:
            // modelBuilder.Entity<Company>()
            //     .HasMany(c => c.Contacts)
            //     .WithOne(contact => contact.Company)
            //     .HasForeignKey(contact => contact.CompanyId);
        }
    }
}
