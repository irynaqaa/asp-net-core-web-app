using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System;

namespace WebApp.Pages.Logging
{
    public class EnrichWithTraceIDModel : PageModel
    {
        private readonly ILogger<EnrichWithTraceIDModel> _logger;

        public EnrichWithTraceIDModel(ILogger<EnrichWithTraceIDModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            var enrichmentConfiguration = new LoggingConfiguration();
            EnrichWithTraceID(enrichmentConfiguration);
        }

        private LoggingConfiguration EnrichWithTraceID(LoggingConfiguration enrichmentConfiguration)
        {
            var traceId = GetTraceId();
            if (!string.IsNullOrEmpty(traceId))
            {
                enrichmentConfiguration.TraceId = traceId;
            }
            return enrichmentConfiguration;
        }

        private string GetTraceId()
        {
            return HttpContext?.TraceIdentifier;
        }
    }

    public class LoggingConfiguration
    {
        public string TraceId { get; set; }
    }
}