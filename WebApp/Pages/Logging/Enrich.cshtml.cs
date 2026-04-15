namespace WebApp.Pages.Logging
{
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class EnrichModel : PageModel
    {
        private readonly LoggingService _loggingService;

        public EnrichModel(LoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public void OnGet()
        {
            try
            {
                var logEvent = new LogEvent { Message = "Page accessed" };
                _loggingService.EnrichLogEvent(logEvent);
            }
            catch
            {
                // Handle exceptions gracefully
            }
        }
    }
}