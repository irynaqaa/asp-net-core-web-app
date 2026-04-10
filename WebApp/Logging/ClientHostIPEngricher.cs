using System;
using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

namespace WebApp.Logging
{
    public class ClientHostIPEngricher : ILogEventEnricher
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClientHostIPEngricher(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString();
                if (ipAddress != null)
                {
                    logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ClientHostIP", ipAddress));
                }
            }
        }
    }
}