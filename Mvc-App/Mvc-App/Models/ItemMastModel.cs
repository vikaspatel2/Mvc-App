using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;

namespace Mvc_App.Models
{
    public class ItemMastModel
    {
        [Key]
        [Column("slno")]
        public int slno { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string HSNCode { get; set; }
        
    }
}
