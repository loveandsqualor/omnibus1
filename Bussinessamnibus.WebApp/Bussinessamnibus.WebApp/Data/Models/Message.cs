namespace Bussinessamnibus.WebApp.Data.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string? From { get; set; }
        public string? To { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public System.DateTime Date { get; set; }
        public bool IsRead { get; set; }
    }
}
