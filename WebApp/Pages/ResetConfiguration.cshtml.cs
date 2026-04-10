namespace WebApp.Pages
{
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class ResetConfigurationModel : PageModel
    {
        private readonly LoggingService _loggingService;
        public string SuccessMessage { get; private set; }

        public ResetConfigurationModel(LoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public void OnGet()
        {
            _loggingService.ResetConfiguration();
            SuccessMessage = "Configuration has been reset successfully.";
        }
    }
}