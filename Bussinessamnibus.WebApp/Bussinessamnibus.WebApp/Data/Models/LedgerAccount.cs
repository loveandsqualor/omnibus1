namespace Bussinessamnibus.WebApp.Data.Models
{
    public class LedgerAccount
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string AccountNumber { get; set; } = "";
        public AccountType Type { get; set; }
        public decimal Balance { get; set; }
    }

    public enum AccountType
    {
        Asset,
        Liability,
        Equity,
        Revenue,
        Expense
    }
}