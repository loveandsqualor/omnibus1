namespace Bussinessamnibus.WebApp.Data.Models
{
    public class Receivable
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Company? Customer { get; set; }
        public DateTime Date { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
        public bool Paid { get; set; }
    }
}