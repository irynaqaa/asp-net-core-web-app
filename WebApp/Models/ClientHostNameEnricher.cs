using System;
using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

namespace WebApp.Models
{
    public class ClientHostNameEnricher : ILogEventEnricher
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClientHostNameEnricher(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context != null)
            {
                var hostName = context.Request.Host.Host;
                logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ClientHostName", hostName));
            }
        }
    }
}