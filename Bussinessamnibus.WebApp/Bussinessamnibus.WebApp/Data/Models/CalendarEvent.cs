namespace Bussinessamnibus.WebApp.Data.Models
{
    public class CalendarEvent
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public System.DateTime Start { get; set; }
        public System.DateTime End { get; set; }
        public bool IsAllDay { get; set; }
    }
}
