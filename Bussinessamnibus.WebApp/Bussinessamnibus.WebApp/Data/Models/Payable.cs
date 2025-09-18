namespace Bussinessamnibus.WebApp.Data.Models
{
    public class Payable
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public Company? Supplier { get; set; }
        public DateTime Date { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
        public bool Paid { get; set; }
    }
}