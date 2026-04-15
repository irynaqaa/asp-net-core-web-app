using System;
using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

public class HttpRequestClientHostIPEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var httpContext = GetHttpContext();
        if (httpContext != null)
        {
            var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString();
            if (!string.IsNullOrEmpty(ipAddress))
            {
                var ipProperty = propertyFactory.CreateProperty("ClientIp", ipAddress);
                logEvent.AddPropertyIfAbsent(ipProperty);
            }
        }
    }

    private HttpContext GetHttpContext()
    {
        return new HttpContextAccessor().HttpContext;
    }
}