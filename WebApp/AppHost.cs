using Microsoft.Extensions.Logging;
using WebApp.Services;

namespace WebApp
{
    public class AppHost
    {
        private readonly ILogger<AppHost> _logger;

        public AppHost(ILogger<AppHost> logger)
        {
            _logger = logger;
        }

        public void Initialize()
        {
            // Existing initialization code
            // Initialize Logging Service
            var loggingService = new LoggingService(_logger);
            loggingService.LogMessage("Application initializing...");
            AppDomain.CurrentDomain.UnhandledException += (sender, e) => {
                loggingService.LogError((Exception)e.ExceptionObject);
            };
        }
    }
}
