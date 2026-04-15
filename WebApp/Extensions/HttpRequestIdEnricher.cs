using Serilog.Core;
using Serilog.Events;

public class HttpRequestIdEnricher : ILogEventEnricher
{
    private readonly string _requestId;

    public HttpRequestIdEnricher(string requestId)
    {
        _requestId = requestId;
    }

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("HttpRequestId", _requestId));
    }
}