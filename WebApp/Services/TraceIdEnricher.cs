using System;
using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

public class TraceIdEnricher : ILogEventEnricher
{
    private const string TraceIdPropertyName = "TraceId";

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var httpContext = GetHttpContext();
        if (httpContext != null && httpContext.Items.ContainsKey("TraceId"))
        {
            var traceId = httpContext.Items["TraceId"].ToString();
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty(TraceIdPropertyName, traceId));
        }
    }

    private HttpContext GetHttpContext()
    {
        return new HttpContextAccessor().HttpContext;
    }
}