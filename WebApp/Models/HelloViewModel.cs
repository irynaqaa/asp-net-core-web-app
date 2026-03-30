using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class HelloViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name can't be longer than 100 characters.")]
        public string Name { get; set; }

        public string GreetingMessage { get; set; }
    }
}
