namespace WebApp.Services
{
    using System;
    using Microsoft.Extensions.Logging;

    public class LoggingService
    {
        private readonly ILogger<LoggingService> _logger;

        public LoggingService(ILogger<LoggingService> logger)
        {
            _logger = logger;
        }

        public void LogError(Exception ex)
        {
            _logger.LogError(ex, ex.Message);
        }

        public void LogInformation(string message)
        {
            _logger.LogInformation(message);
        }
    }
}