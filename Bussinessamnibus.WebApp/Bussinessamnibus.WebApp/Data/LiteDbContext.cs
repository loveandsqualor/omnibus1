using LiteDB;
using Bussinessamnibus.WebApp.Data.Models;

namespace Bussinessamnibus.WebApp.Data
{
    public class LiteDbContext : System.IDisposable
    {
        public LiteDatabase Database { get; }

        public LiteDbContext()
        {
            Database = new LiteDatabase(@"Filename=MyData.db;Mode=Shared");
        }

        public ILiteCollection<Company> Companies => Database.GetCollection<Company>("companies");
        public ILiteCollection<Contact> Contacts => Database.GetCollection<Contact>("contacts");
        public ILiteCollection<Lead> Leads => Database.GetCollection<Lead>("leads");
        public ILiteCollection<Opportunity> Opportunities => Database.GetCollection<Opportunity>("opportunities");
        public ILiteCollection<Activity> Activities => Database.GetCollection<Activity>("activities");
        public ILiteCollection<Account> Accounts => Database.GetCollection<Account>("accounts");
        public ILiteCollection<JournalEntry> JournalEntries => Database.GetCollection<JournalEntry>("journal_entries");
        public ILiteCollection<Transaction> Transactions => Database.GetCollection<Transaction>("transactions");
        public ILiteCollection<CalendarEvent> CalendarEvents => Database.GetCollection<CalendarEvent>("calendar_events");
        public ILiteCollection<Message> Messages => Database.GetCollection<Message>("messages");
        public ILiteCollection<Document> Documents => Database.GetCollection<Document>("documents");

        public void Dispose()
        {
            Database.Dispose();
        }
    }
}
