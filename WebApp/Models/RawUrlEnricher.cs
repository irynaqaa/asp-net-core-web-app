using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

public class RawUrlEnricher : ILogEventEnricher
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public RawUrlEnricher(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            var rawUrl = httpContext.Request.Path + httpContext.Request.QueryString;
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("RawUrl", rawUrl));
        }
    }
}