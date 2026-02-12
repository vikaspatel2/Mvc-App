using System.ComponentModel.DataAnnotations;

namespace Mvc_App.Models
{
    public class SignInWithModel
    {
        [Required(ErrorMessage = "Email is required")]
        public string EmailAddress { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }

    public class UserSignInResult
    {
        public string EmailAddress { get; set; }
        public string PasswordHash { get; set; }
    }
}
