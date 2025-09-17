namespace Bussinessamnibus.WebApp.Data.Models
{
    public class Document
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Path { get; set; }
        public string? CreatedBy { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public string? ModifiedBy { get; set; }
        public System.DateTime ModifiedAt { get; set; }
    }
}
