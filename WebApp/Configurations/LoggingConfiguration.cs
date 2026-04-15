using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;

public class LoggingConfiguration
{
    public void ConfigureLogging(ILoggingBuilder logging)
    {
        logging.ClearProviders();
        logging.AddSerilog(CreateLogger(), dispose: true);
    }

    private ILogger CreateLogger()
    {
        return new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.WithUsername()
            .WriteTo.Console()
            .CreateLogger();
    }
}