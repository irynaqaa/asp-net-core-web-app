using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<PasswordFilterService>();
        services.AddSingleton<LoggingService>();
        services.AddSingleton<LoggingConfigurationService>();
        ConfigureLogging(services);
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseAuthorization();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapRazorPages();
        });
    }

    private void ConfigureLogging(IServiceCollection services)
    {
        Log.Logger = new LoggerConfiguration()
            .Enrich.With<EnrichWithUserAgent>()
            .Enrich.With<EnrichWithReferrerURL>()
            .Enrich.With<EnrichWithHttpRequestType>()
            .Enrich.With<EnrichWithHttpRequestNumber>()
            .Enrich.With<EnrichWithHttpRequestId>()
            .Enrich.With<EnrichWithClientHostName>()
            .Enrich.With<ClaimValueEnricher>()
            .WriteTo.Console()
            .CreateLogger();

        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.ClearProviders();
            loggingBuilder.AddSerilog();
        });
    }
}