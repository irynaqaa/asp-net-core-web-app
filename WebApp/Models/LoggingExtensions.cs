using System;
using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Configuration;

public static class LoggingExtensions
{
    public static LoggerConfiguration EnrichWithClientHostIP(this LoggerEnrichmentConfiguration enrichmentConfiguration)
    {
        if (enrichmentConfiguration == null)
        {
            throw new ArgumentNullException(nameof(enrichmentConfiguration));
        }

        var enricher = new HttpRequestClientHostIPEnricher();
        return enrichmentConfiguration.With(enricher);
    }
}