using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;

public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<SerilogWebClassicConfiguration>();
        services.AddSingleton<LoggingConfiguration>();
        services.AddScoped<LoggingService>();
        services.AddScoped<ErrorLoggingService>();

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.WithURLReferrer()
            .Enrich.With<TraceIdEnricher>()
            .Enrich.WithClientHostName()
            .Enrich.WithClaimValue()
            .WriteTo.Console()
            .CreateLogger();
        
        services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog());
    }

    public void Configure(IApplicationBuilder app)
    {
        app.UseMiddleware<ErrorLoggingMiddleware>();
        app.UseMiddleware<LoggingMiddleware>();
        app.UseRouting();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapRazorPages();
        });
    }
}