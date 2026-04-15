using System;

namespace WebApp.Configuration
{
    public class LoggingSettings
    {
        public LogLevel LogLevel { get; set; }
        public string LogFilePath { get; set; }
        public bool EnableConsoleLogging { get; set; }
    }

    public class LogLevel
    {
        public string Default { get; set; }
        public string Microsoft { get; set; }
        public string MicrosoftHostingLifetime { get; set; }
    }
}