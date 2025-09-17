namespace Bussinessamnibus.WebApp.Data.Models
{
    public class Opportunity
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }
        public int? ContactId { get; set; }
        public Contact? Contact { get; set; }
        public decimal Amount { get; set; }
        public string? Stage { get; set; }
        public DateTime? CloseDate { get; set; }
    }
}
