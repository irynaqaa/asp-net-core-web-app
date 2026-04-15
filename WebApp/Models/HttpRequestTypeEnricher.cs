using System;
using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

public class HttpRequestTypeEnricher : ILogEventEnricher
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpRequestTypeEnricher(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            var requestType = httpContext.Request.Method;
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("HttpRequestType", requestType));
        }
    }
}