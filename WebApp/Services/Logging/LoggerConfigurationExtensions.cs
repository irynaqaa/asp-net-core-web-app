using Microsoft.Extensions.Logging;
using System;

namespace WebApp.Services.Logging
{
    public static class LoggerConfigurationExtensions
    {
        public static LoggerEnrichmentConfiguration URLReferrer(this LoggerEnrichmentConfiguration enrichmentConfiguration, string propertyName)
        {
            if (enrichmentConfiguration == null)
            {
                throw new ArgumentNullException(nameof(enrichmentConfiguration));
            }

            var enricher = new HttpRequestUrlReferrerEnricher(propertyName);
            enrichmentConfiguration.With(enricher);
            return enrichmentConfiguration;
        }
    }

    public class HttpRequestUrlReferrerEnricher : ILogEventEnricher
    {
        private readonly string _propertyName;

        public HttpRequestUrlReferrerEnricher(string propertyName)
        {
            _propertyName = propertyName;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var urlReferrer = logEvent.Properties["HttpRequest"].ToString(); // Example of how to get the referrer
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty(_propertyName, urlReferrer));
        }
    }
}