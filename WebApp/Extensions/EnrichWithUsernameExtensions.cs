using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Configuration;

namespace WebApp.Extensions
{
    public static class EnrichWithUsernameExtensions
    {
        public static LoggerConfiguration EnrichWithUsername(this LoggerEnrichmentConfiguration enrichmentConfiguration, IHttpContextAccessor httpContextAccessor)
        {
            var httpContext = httpContextAccessor.HttpContext;
            string username = null;

            if (httpContext != null)
            {
                var user = httpContext.User;
                username = user?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
            }

            enrichmentConfiguration.WithProperty("Username", username);
            return enrichmentConfiguration;
        }
    }
}