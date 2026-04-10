namespace WebApp.Pages.Logging
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;
    using System.ComponentModel.DataAnnotations;

    public class EditModel : PageModel
    {
        private readonly ILogger<EditModel> _logger;

        public EditModel(ILogger<EditModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        [Required]
        public string LogLevel { get; set; }

        [BindProperty]
        [Required]
        public string OutputTemplate { get; set; }

        public void OnGet()
        {
            // Initialize properties with current logging configuration values
            LogLevel = "Information"; // Replace with actual retrieval logic
            OutputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}] {Message}{NewLine}{Exception}"; // Replace with actual retrieval logic
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var configuration = new SerilogWebClassicConfiguration
            {
                LogLevel = LogLevel,
                OutputTemplate = OutputTemplate
            };

            // Update the current instance with the new values
            // Logic to apply the configuration

            return RedirectToPage("./Index");
        }
    }

    public class SerilogWebClassicConfiguration
    {
        public string LogLevel { get; set; }
        public string OutputTemplate { get; set; }
    }
}