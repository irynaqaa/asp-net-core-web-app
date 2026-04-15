using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;

namespace WebApp.Models
{
    public static class LoggerEnrichmentExtensions
    {
        public static LoggerConfiguration EnrichWithClientHostName(this LoggerConfiguration enrichmentConfiguration)
        {
            if (enrichmentConfiguration == null)
            {
                throw new ArgumentNullException(nameof(enrichmentConfiguration));
            }

            return enrichmentConfiguration.With(new ClientHostNameEnricher());
        }
    }
}