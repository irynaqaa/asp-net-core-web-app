namespace WebApp.Models
{
    using System.ComponentModel.DataAnnotations;

    public class RedirectViewModel
    {
        [Required(ErrorMessage = "Path is required.")]
        public string Path { get; set; }

        // Additional properties can be added here as needed
    }
}