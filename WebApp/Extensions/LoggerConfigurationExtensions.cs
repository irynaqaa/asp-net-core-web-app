using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;

public static class LoggerConfigurationExtensions
{
    public static LoggerEnrichmentConfiguration ClientHostName(this LoggerEnrichmentConfiguration enrichmentConfiguration)
    {
        if (enrichmentConfiguration == null)
        {
            throw new ArgumentNullException(nameof(enrichmentConfiguration));
        }

        var enricher = new HttpRequestClientHostNameEnricher();
        enrichmentConfiguration.With(enricher);
        return enrichmentConfiguration;
    }

    public static LoggerEnrichmentConfiguration UserName(this LoggerEnrichmentConfiguration enrichmentConfiguration, string anonymousUsername)
    {
        if (enrichmentConfiguration == null)
        {
            throw new ArgumentNullException(nameof(enrichmentConfiguration));
        }

        var httpContextAccessor = enrichmentConfiguration.GetService<IHttpContextAccessor>();
        var httpContext = httpContextAccessor?.HttpContext;
        var userName = httpContext?.User?.Identity?.Name ?? anonymousUsername;

        enrichmentConfiguration.WithProperty("UserName", userName);
        return enrichmentConfiguration;
    }
}