using System;
using System.Collections.Generic;
using Serilog.Core;

namespace WebApp.Models
{
    public class LoggerEnrichmentConfiguration
    {
        private readonly List<ILogEventEnricher> _enrichers;

        public LoggerEnrichmentConfiguration()
        {
            _enrichers = new List<ILogEventEnricher>();
        }

        public LoggerEnrichmentConfiguration With(ILogEventEnricher enricher)
        {
            _enrichers.Add(enricher);
            return this;
        }

        public IEnumerable<ILogEventEnricher> GetEnrichers()
        {
            return _enrichers.AsReadOnly();
        }
    }
}