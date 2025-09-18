using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Bussinessamnibus.WebApp.Data.Models
{
    public class Warehouse
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public virtual ICollection<Item> Items { get; set; } = new List<Item>();
    }
}
