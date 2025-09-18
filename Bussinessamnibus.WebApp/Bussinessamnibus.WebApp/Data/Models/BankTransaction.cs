namespace Bussinessamnibus.WebApp.Data.Models
{
    public class BankTransaction
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = "";
        public decimal Amount { get; set; }
        public int BankAccountId { get; set; }
        public LedgerAccount? BankAccount { get; set; }
    }
}