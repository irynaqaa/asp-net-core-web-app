using System;

namespace WebApp.Models
{
    public class LoggingConfiguration
    {
        public string UserAgent { get; set; }
        public string LogLevel { get; set; }
        public string OutputTemplate { get; set; }
        public string ConnectionString { get; set; }
        public string ApplicationName { get; set; }
        public string Environment { get; set; }
        public bool IncludeScopes { get; set; }
    }
}

using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;

public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        var loggingConfig = new LoggingConfiguration
        {
            UserAgent = "YourUserAgent",
            LogLevel = "Information",
            OutputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}] {Message}{NewLine}{Exception}",
            ConnectionString = "YourConnectionString",
            ApplicationName = "YourApplicationName",
            Environment = "Development",
            IncludeScopes = true
        };

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Is(Enum.Parse<LogEventLevel>(loggingConfig.LogLevel))
            .Enrich.With(new HttpSessionIDEnricher())
            .Enrich.With(new HttpRequestTypeEnricher())
            .WriteTo.Console(outputTemplate: loggingConfig.OutputTemplate)
            .CreateLogger();

        services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));
    }
}

public class HttpSessionIDEnricher : Serilog.Core.ILogEventEnricher
{
    public void Enrich(Serilog.Events.LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var sessionId = "YourSessionID"; // Retrieve session ID logic
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("SessionID", sessionId));
    }
}

public class HttpRequestTypeEnricher : Serilog.Core.ILogEventEnricher
{
    public void Enrich(Serilog.Events.LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var requestType = "YourRequestType"; // Retrieve request type logic
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("RequestType", requestType));
    }
}