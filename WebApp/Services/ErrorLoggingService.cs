using System;
using System.IO;
using Microsoft.Extensions.Logging;

namespace WebApp.Services
{
    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }

    public class ErrorLoggingService
    {
        private const string ErrorLogPath = "path/to/error.log";
        private readonly ILogger<ErrorLoggingService> _logger;

        public ErrorLoggingService(ILogger<ErrorLoggingService> logger)
        {
            _logger = logger;
        }

        public void LogError(Exception ex, string message, string userContext = null)
        {
            // Log the error details
            var errorDetails = $"{DateTime.UtcNow}: {message}\nException: {ex.GetType()}\nMessage: {ex.Message}\nStackTrace: {ex.StackTrace}\nUser Context: {userContext}\n";
            File.AppendAllText(ErrorLogPath, errorDetails);
            _logger.LogError(errorDetails);
        }
    }
}
