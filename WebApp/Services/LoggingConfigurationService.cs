using System;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace WebApp.Services
{
    public class LoggingConfigurationService
    {
        private static readonly Lazy<LoggingConfigurationService> _instance = new Lazy<LoggingConfigurationService>(() => new LoggingConfigurationService());
        private SerilogWebClassicConfiguration _configuration;

        private LoggingConfigurationService()
        {
            _configuration = new SerilogWebClassicConfiguration();
        }

        public static LoggingConfigurationService Instance => _instance.Value;

        public SerilogWebClassicConfiguration GetConfiguration()
        {
            return _configuration;
        }

        public void Edit(Action<SerilogWebClassicConfiguration> configure)
        {
            configure(_configuration);
        }
    }

    public class SerilogWebClassicConfiguration
    {
        // Configuration properties go here
    }
}