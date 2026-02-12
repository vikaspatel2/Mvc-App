using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc_App.Models
{
    public class BranchMast
    {
        [Key]
        [Column("slno")]
        public int slno { get; set; }
        [Required(ErrorMessage = "BranchName is required")]
        public string BranchName { get; set; }
        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }
        [Required(ErrorMessage = "City is required")]
        public string City { get; set; }
        [Required(ErrorMessage = "State is required")]
        public string State { get; set; }
        [Required(ErrorMessage = "Zip Code is required"), RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid Zip Code")]
        public  string ZIP { get; set; }
        [Required]
        public  string GSTIN { get; set; }
        [Required(ErrorMessage = "ContactPerson is required")]
        public string ContactPerson { get; set; }
        [Required(ErrorMessage = "Phone is required"), RegularExpression(@"^\d{10}$", ErrorMessage = "Phone must be 10 digits")]
        public string Phone { get; set; }
        public string? Email { get; set; }
    }

    public class BranchListView
    {
        public string BranchName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZIP { get; set; } = string.Empty;
        public string? GSTIN { get; set; }
        public string ContactPerson { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

    }
}
