using System;
using Microsoft.Extensions.Logging;

namespace WebApp.Models
{
    public static class LoggerEnrichmentConfigurationExtensions
    {
        public static LoggerEnrichmentConfiguration EnrichWithHttpRequestType(this LoggerEnrichmentConfiguration enrichmentConfiguration)
        {
            if (enrichmentConfiguration == null)
            {
                throw new ArgumentNullException(nameof(enrichmentConfiguration));
            }

            var httpRequestTypeEnricher = new HttpRequestTypeEnricher();
            enrichmentConfiguration.With(httpRequestTypeEnricher);
            return enrichmentConfiguration;
        }

        public static LoggerEnrichmentConfiguration EnrichWithHttpRequestURL(this LoggerEnrichmentConfiguration enrichmentConfiguration)
        {
            if (enrichmentConfiguration == null)
            {
                throw new ArgumentNullException(nameof(enrichmentConfiguration));
            }

            var httpRequestUrlEnricher = new HttpRequestUrlEnricher();
            enrichmentConfiguration.With(httpRequestUrlEnricher);
            return enrichmentConfiguration;
        }
    }
}