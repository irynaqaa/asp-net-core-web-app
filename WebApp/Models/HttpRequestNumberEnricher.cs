using System;
using Serilog.Core;
using Serilog.Events;
using Microsoft.AspNetCore.Http;

public class HttpRequestNumberEnricher : ILogEventEnricher
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpRequestNumberEnricher(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context != null)
        {
            var requestNumber = context.Items["RequestNumber"]?.ToString() ?? Guid.NewGuid().ToString();
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("RequestNumber", requestNumber));
        }
    }
}