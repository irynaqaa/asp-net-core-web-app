using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Serilog;
using System;

namespace WebApp.Extensions
{
    public static class LoggerEnrichmentExtensions
    {
        public static LoggerConfiguration EnrichWithUserAgent(this LoggerConfiguration enrichmentConfiguration)
        {
            if (enrichmentConfiguration == null) throw new ArgumentNullException(nameof(enrichmentConfiguration));
            var httpContext = new HttpContextAccessor().HttpContext;
            var userAgent = httpContext?.Request.Headers["User-Agent"].ToString();
            if (!string.IsNullOrEmpty(userAgent))
            {
                enrichmentConfiguration = enrichmentConfiguration.Enrich.WithProperty("UserAgent", userAgent);
            }
            return enrichmentConfiguration;
        }

        public static LoggerConfiguration EnrichWithReferrerURL(this LoggerConfiguration loggerConfiguration)
        {
            if (loggerConfiguration == null) throw new ArgumentNullException(nameof(loggerConfiguration));
            var referrerUrlEnricher = new ReferrerUrlEnricher();
            loggerConfiguration = loggerConfiguration.Enrich.With(referrerUrlEnricher);
            return loggerConfiguration;
        }

        public static LoggerEnrichmentConfiguration EnrichWithClaimValue(this LoggerEnrichmentConfiguration enrichmentConfiguration, string claimType, string claimValue)
        {
            if (enrichmentConfiguration == null) throw new ArgumentNullException(nameof(enrichmentConfiguration));
            if (string.IsNullOrEmpty(claimType)) throw new ArgumentException("Claim type cannot be null or empty.", nameof(claimType));
            if (claimValue == null) throw new ArgumentException("Claim value cannot be null.", nameof(claimValue));
            var claimValueEnricher = new ClaimValueEnricher(claimType, claimValue);
            enrichmentConfiguration = enrichmentConfiguration.With(claimValueEnricher);
            return enrichmentConfiguration;
        }
    }
}