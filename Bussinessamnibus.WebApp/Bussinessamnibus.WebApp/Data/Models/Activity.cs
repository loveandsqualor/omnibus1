namespace Bussinessamnibus.WebApp.Data.Models
{
    public class Activity
    {
        public int Id { get; set; }
        public string? Subject { get; set; }
        public string? Type { get; set; }
        public DateTime? DueDate { get; set; }
        public int? ContactId { get; set; }
        public Contact? Contact { get; set; }
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }
    }
}
