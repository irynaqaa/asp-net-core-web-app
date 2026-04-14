using System;
using Microsoft.Extensions.Logging;

namespace WebApp.Services
{
    public class LoggingConfiguration
    {
        public bool IsLoggingEnabled { get; set; }
        public LogLevel StaticLogLevel { get; set; }
        public LogLevel DynamicLogLevel { get; set; }
    }

    public class LoggingService
    {
        private readonly LoggingConfiguration _loggingConfiguration;
        private readonly ILogger<LoggingService> _logger;

        public LoggingService(LoggingConfiguration loggingConfiguration, ILogger<LoggingService> logger)
        {
            _loggingConfiguration = loggingConfiguration;
            _logger = logger;
        }

        public void LogInformation(string message)
        {
            if (ShouldLog(LogLevel.Information))
            {
                _logger.LogInformation(message);
            }
        }

        public void LogWarning(string message)
        {
            if (ShouldLog(LogLevel.Warning))
            {
                _logger.LogWarning(message);
            }
        }

        public void LogError(string message)
        {
            if (ShouldLog(LogLevel.Error))
            {
                _logger.LogError(message);
            }
        }

        public void EnableLogging()
        {
            _loggingConfiguration.IsLoggingEnabled = true;
        }

        public void DisableLogging()
        {
            _loggingConfiguration.IsLoggingEnabled = false;
        }

        public void SetStaticLogLevel(LogLevel logLevel)
        {
            _loggingConfiguration.StaticLogLevel = logLevel;
        }

        public void SetDynamicLogLevel(LogLevel logLevel)
        {
            _loggingConfiguration.DynamicLogLevel = logLevel;
        }

        private bool ShouldLog(LogLevel logLevel)
        {
            return _loggingConfiguration.IsLoggingEnabled && 
                   (logLevel >= _loggingConfiguration.StaticLogLevel || logLevel >= _loggingConfiguration.DynamicLogLevel);
        }
    }
}