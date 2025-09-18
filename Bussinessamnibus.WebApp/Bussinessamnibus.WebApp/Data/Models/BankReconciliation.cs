namespace Bussinessamnibus.WebApp.Data.Models
{
    public class BankReconciliation
    {
        public int Id { get; set; }
        public int BankAccountId { get; set; }
        public LedgerAccount? BankAccount { get; set; }
        public DateTime StatementDate { get; set; }
        public decimal StatementBalance { get; set; }
        public List<BankTransaction> UnreconciledTransactions { get; set; } = new();
    }
}