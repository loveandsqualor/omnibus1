namespace Bussinessamnibus.WebApp.Data.Models
{
    public class JournalEntry
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = "";
        public List<JournalEntryItem> Items { get; set; } = new();
    }

    public class JournalEntryItem
    {
        public int Id { get; set; }
        public int LedgerAccountId { get; set; }
        public LedgerAccount? LedgerAccount { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
