using System;
using Serilog;
using Serilog.Core;

namespace WebApp.Logging
{
    public static class LoggerConfigurationExtensions
    {
        public static LoggerConfiguration ClientHostIP(this LoggerEnrichmentConfiguration enrichmentConfiguration)
        {
            if (enrichmentConfiguration == null)
            {
                throw new ArgumentNullException(nameof(enrichmentConfiguration));
            }

            var enricher = new ClientHostIPEngricher();
            return enrichmentConfiguration.With(enricher);
        }
    }

    public class ClientHostIPEngricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory factory)
        {
            var clientIp = GetClientIp(); // Implement your logic to get the client IP
            logEvent.AddPropertyIfAbsent(factory.CreateProperty("ClientHostIP", clientIp));
        }

        private string GetClientIp()
        {
            // Logic to retrieve the client IP address
            return "127.0.0.1"; // Placeholder for actual implementation
        }
    }
}