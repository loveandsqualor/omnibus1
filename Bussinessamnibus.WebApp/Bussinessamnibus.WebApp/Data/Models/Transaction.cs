namespace Bussinessamnibus.WebApp.Data.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public Account? Account { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string? MetrcSaleId { get; set; }
    }
}
