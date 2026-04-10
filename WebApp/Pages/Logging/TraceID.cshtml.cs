namespace WebApp.Pages.Logging
{
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class TraceIDModel : PageModel
    {
        private readonly ILogger<TraceIDModel> _logger;

        public TraceIDModel(ILogger<TraceIDModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            ConfigureLoggingWithTraceId();
        }

        private void ConfigureLoggingWithTraceId()
        {
            // Implementation for configuring logger with TraceIdEnricher
            // This is a placeholder for the actual logging configuration logic
            _logger.LogInformation("Logging configured with Trace ID.");
        }
    }
}