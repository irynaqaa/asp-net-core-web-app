using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Serilog;
using System;

namespace WebApp.Services
{
    public class LoggingService
    {
        public static LoggingConfiguration CurrentConfiguration { get; private set; } = DefaultConfiguration;
        private static readonly LoggingConfiguration DefaultConfiguration = new LoggingConfiguration();
        private LoggingConfiguration loggingConfiguration;
        private Func<HttpContext, bool> ignoreRequestFilter;
        private bool isEnabled = true;
        private readonly ILogger<LoggingService> logger;

        public LoggingService(ILogger<LoggingService> logger)
        {
            this.logger = logger;
        }

        public void ResetConfiguration()
        {
            CurrentConfiguration = DefaultConfiguration;
            logger.Information("Logging configuration has been reset to default.");
        }

        public void CustomizeLogging(Action<LoggingConfiguration> configure)
        {
            if (configure == null) throw new ArgumentNullException(nameof(configure));
            var newConfig = new LoggingConfiguration();
            configure(newConfig);
            CurrentConfiguration = newConfig;
        }

        public void ConfigureLogging(LoggerConfiguration loggerConfiguration)
        {
            loggerConfiguration.Enrich.WithClientHostIP();
        }

        public LoggingService IgnoreRequestsMatching(Func<HttpContext, bool> filter)
        {
            if (filter == null) throw new ArgumentNullException(nameof(filter));
            ignoreRequestFilter = filter;
            return this;
        }

        public void Disable()
        {
            isEnabled = false;
        }

        public void Reset()
        {
            // Reset logging properties to default values
        }

        public Exception GetLastSerilogWebError(HttpContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            if (context.Items.TryGetValue("ErrorKey", out var error))
            {
                return error as Exception;
            }
            return null;
        }

        public void AddSerilogWebError(HttpContext context, Exception exception)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            try
            {
                logger.Error(exception, "An error occurred.");
                AddSerilogWebErrorInternal(context, exception);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "An error occurred while logging an error.");
            }
        }

        private void AddSerilogWebErrorInternal(HttpContext context, Exception exception)
        {
            context.Items["ErrorKey"] = exception;
        }
    }

    public class LoggingConfiguration
    {
        // Define properties for logging configuration
    }
}