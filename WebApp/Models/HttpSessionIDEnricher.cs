using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

public class HttpSessionIDEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var httpContext = GetHttpContext();
        if (httpContext != null && httpContext.Session != null)
        {
            var sessionId = httpContext.Session.Id;
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("SessionId", sessionId));
        }
    }

    private HttpContext GetHttpContext()
    {
        return new HttpContextAccessor().HttpContext;
    }
}