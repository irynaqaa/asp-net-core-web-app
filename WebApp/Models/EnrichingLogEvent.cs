using System;
using Microsoft.Extensions.Logging;

namespace WebApp.Models
{
    public class EnrichingLogEvent
    {
        private readonly ILogger<EnrichingLogEvent> _logger;

        public EnrichingLogEvent(ILogger<EnrichingLogEvent> logger)
        {
            _logger = logger;
        }

        public void LogEvent(string message, object logEvent)
        {
            if (logEvent == null)
            {
                throw new ArgumentNullException(nameof(logEvent));
            }

            var enrichedLogEvent = Enrich(logEvent);
            _logger.LogInformation("{Message} {@LogEvent}", message, enrichedLogEvent);
        }

        private object Enrich(object logEvent)
        {
            // Assuming RequestNumberEnricher is a class that enriches log events with a request number
            var requestNumberEnricher = new RequestNumberEnricher();
            return requestNumberEnricher.Enrich(logEvent);
        }
    }

    public class RequestNumberEnricher
    {
        public object Enrich(object logEvent)
        {
            // Logic to enrich logEvent with request number
            // This is a placeholder for the actual enrichment logic
            return logEvent; // Return the enriched logEvent
        }
    }
}