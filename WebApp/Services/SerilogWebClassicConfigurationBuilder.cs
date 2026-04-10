using System;
using System.Collections.Generic;

namespace WebApp.Services
{
    public class SerilogWebClassicConfigurationBuilder
    {
        public LoggingConfiguration Build(bool isEnabled, Func<int> logLevelEvaluator, ILogger customLogger, bool logPostedFormData, int formDataLoggingLevel, bool filterPasswordsInFormData, List<string> filteredKeywordsInFormData)
        {
            var loggingConfig = new LoggingConfiguration
            {
                IsEnabled = isEnabled,
                LogLevel = isEnabled ? logLevelEvaluator() : LogLevel.Information,
                CustomLogger = customLogger,
                LogPostedFormData = logPostedFormData,
                FormDataLoggingLevel = formDataLoggingLevel,
                FilterPasswordsInFormData = filterPasswordsInFormData,
                FilteredKeywordsInFormData = filteredKeywordsInFormData
            };

            if (filterPasswordsInFormData)
            {
                // Logic to filter out sensitive information
            }

            return loggingConfig;
        }
    }

    public class LoggingConfiguration
    {
        public bool IsEnabled { get; set; }
        public int LogLevel { get; set; }
        public ILogger CustomLogger { get; set; }
        public bool LogPostedFormData { get; set; }
        public int FormDataLoggingLevel { get; set; }
        public bool FilterPasswordsInFormData { get; set; }
        public List<string> FilteredKeywordsInFormData { get; set; }
    }

    public interface ILogger
    {
        void Log(string message);
    }

    public static class LogLevel
    {
        public const int Information = 1;
        public const int Warning = 2;
        public const int Error = 3;
    }
}