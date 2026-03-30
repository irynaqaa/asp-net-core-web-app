using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class HelloRequest
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
    }
}
