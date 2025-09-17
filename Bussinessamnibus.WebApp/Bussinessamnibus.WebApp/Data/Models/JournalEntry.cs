using System.Collections.Generic;

namespace Bussinessamnibus.WebApp.Data.Models
{
    public class JournalEntry
    {
        public int Id { get; set; }
        public System.DateTime Date { get; set; }
        public string? Memo { get; set; }
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
