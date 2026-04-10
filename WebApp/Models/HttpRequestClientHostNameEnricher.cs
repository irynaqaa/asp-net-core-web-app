using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

public class HttpRequestClientHostNameEnricher : ILogEventEnricher
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpRequestClientHostNameEnricher(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context != null)
        {
            var clientHostName = context.Connection.RemoteIpAddress?.ToString();
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ClientHostName", clientHostName));
        }
    }
}