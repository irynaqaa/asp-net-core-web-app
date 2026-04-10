namespace WebApp.Pages
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using SerilogWebClassic;

    public class LoggingConfigurationPageModel : PageModel
    {
        [BindProperty]
        public string LogLevel { get; set; }

        [BindProperty]
        public string OutputTemplate { get; set; }

        public void OnGet()
        {
            // Initialize with existing configuration values if applicable
            LogLevel = "Information"; // Example default value
            OutputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}] {Message}{NewLine}{Exception}"; // Example default value
        }

        public IActionResult OnPost()
        {
            var configurationBuilder = new SerilogWebClassicConfigurationBuilder();
            var loggingConfiguration = configurationBuilder
                .SetLogLevel(LogLevel)
                .SetOutputTemplate(OutputTemplate)
                .Build();

            // Store or utilize the generated configuration as needed

            return RedirectToPage("Success"); // Redirect to a success page or handle accordingly
        }
    }
}