using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc_App.Models
{

    public class Register
    {
        [Key]
        [Column("slno")]
        public int slno { get; set; }

        [Required(ErrorMessage ="UserName is required"), StringLength(20, MinimumLength = 3)]
        public required string Username { get; set; }

        [Required(ErrorMessage = "Email is required"), EmailAddress(ErrorMessage = "Invalid Email Address")]
        public required string EmailAddress { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public required string PasswordHash { get; set; }
        [Required, Compare("PasswordHash", ErrorMessage = "Passwords do not match")]
        public required string PasswordConfirmed { get; set; }
        [Required(ErrorMessage = "Address is required")]
        public required string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        public required string City { get; set; }

        [Required(ErrorMessage = "State is required")]
        public required string State { get; set; }

        [Required(ErrorMessage = "Zip Code is required"), RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid Zip Code")]
        public required string ZipCode { get; set; }
        

    }

    public class ProcResult { public int Result { get; set; } }

    
}
