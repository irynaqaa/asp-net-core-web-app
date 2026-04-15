using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;

namespace WebApp.Models
{
    public static class LoggerExtensions
    {
        public static LoggerConfiguration EnrichWithHttpSessionID(this LoggerEnrichmentConfiguration enrichmentConfiguration)
        {
            if (enrichmentConfiguration == null) throw new ArgumentNullException(nameof(enrichmentConfiguration));
            return enrichmentConfiguration.With<HttpSessionIDEnricher>();
        }

        public static LoggerConfiguration EnrichWithHttpRequestNumber(this LoggerEnrichmentConfiguration enrichmentConfiguration)
        {
            if (enrichmentConfiguration == null) throw new ArgumentNullException(nameof(enrichmentConfiguration));
            return enrichmentConfiguration.With<HttpRequestNumberEnricher>();
        }
    }

    public class HttpSessionIDEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("HttpSessionID", GetHttpSessionID()));
        }

        private string GetHttpSessionID()
        {
            // Logic to retrieve the HTTP session ID
            return "session-id"; // Placeholder
        }
    }

    public class HttpRequestNumberEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("HttpRequestNumber", GetHttpRequestNumber()));
        }

        private int GetHttpRequestNumber()
        {
            // Logic to retrieve the HTTP request number
            return 1; // Placeholder
        }
    }
}