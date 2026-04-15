using Serilog.Core;
using Serilog.Events;

public class ClaimValueEnricher : IEnricher
{
    private readonly string _claimType;
    private readonly string _claimValue;

    public ClaimValueEnricher(string claimType, string claimValue)
    {
        _claimType = claimType;
        _claimValue = claimValue;
    }

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(_claimType, _claimValue));
    }
}