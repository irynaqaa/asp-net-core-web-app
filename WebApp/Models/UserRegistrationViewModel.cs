using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class UserRegistrationViewModel
    {
        [Required]
        public string DisplayName { get; set; }

        [Required(ErrorMessage = "Email is required")] 
        [EmailAddress(ErrorMessage = "Invalid email address format")] 
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")] 
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm password is required")] 
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")] 
        public string ConfirmPassword { get; set; }

        public bool AutoLogin { get; set; }
    }
}
