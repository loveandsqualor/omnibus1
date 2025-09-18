namespace Bussinessamnibus.WebApp.Data.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Contact? Employee { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = "";
        public decimal Amount { get; set; }
        public bool Reimbursed { get; set; }
    }
}