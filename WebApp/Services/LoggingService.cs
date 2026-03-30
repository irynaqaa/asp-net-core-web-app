using System;
using Microsoft.Extensions.Logging;

namespace WebApp.Services
{
    public class LoggingService
    {
        private readonly ILogger<LoggingService> _logger;

        public LoggingService(ILogger<LoggingService> logger)
        {
            _logger = logger;
        }

        public void LogMessage(string message)
        {
            _logger.LogInformation(message);
        }

        public void LogError(Exception ex, string requestPath = null, string userInfo = null)
        {
            var message = $"{ex.Message}\n{ex.StackTrace}";
            if (!string.IsNullOrEmpty(requestPath))
            {
                message += $"\nRequest Path: {requestPath}";
            }
            if (!string.IsNullOrEmpty(userInfo))
            {
                message += $"\nUser Info: {userInfo}";
            }
            _logger.LogError(message);
        }
    }
}
