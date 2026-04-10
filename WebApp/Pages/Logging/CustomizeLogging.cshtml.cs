namespace WebApp.Pages.Logging
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using System.Threading.Tasks;

    public class CustomizeLoggingModel : PageModel
    {
        private readonly LoggingService _loggingService;

        public CustomizeLoggingModel(LoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public async Task<IActionResult> OnPostAsync(LoggingConfiguration loggingConfiguration)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _loggingService.CustomizeLogging(config =>
            {
                config.LogLevel = loggingConfiguration.LogLevel;
                config.LogFilePath = loggingConfiguration.LogFilePath;
                // Add other configuration properties as needed
            });

            TempData["SuccessMessage"] = "Logging configuration updated successfully.";
            return RedirectToPage();
        }
    }
}