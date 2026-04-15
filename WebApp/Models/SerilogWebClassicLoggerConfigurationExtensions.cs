using System;
using Serilog;
using Serilog.Configuration;

namespace WebApp.Models
{
    public static class SerilogWebClassicLoggerConfigurationExtensions
    {
        public static LoggerConfiguration EnrichWithRawURL(this LoggerConfiguration enrichmentConfiguration)
        {
            if (enrichmentConfiguration == null)
            {
                throw new ArgumentNullException(nameof(enrichmentConfiguration));
            }

            var rawUrlEnricher = new RawUrlEnricher();
            return enrichmentConfiguration.Enrich.With(rawUrlEnricher);
        }
    }
}