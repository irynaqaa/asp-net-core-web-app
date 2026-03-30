using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class AppHost : IHost
{
    public AppHost()
    {
        // Set application name
        var appName = "MyApp";
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // Set the web host physical path
        // Updated to use a proper method for setting the content root
        app.UsePathBase(env.ContentRootPath);

        // Enable query string handling
        app.UseRouting();
        app.UseEndpoints(endpoints => {
            endpoints.MapControllers();
        });

        // Ensure secure cookies
        app.UseCookiePolicy(new CookiePolicyOptions
        {
            MinimumSameSitePolicy = SameSiteMode.None
        });

        // Set JSON serialization options
        // Utilize the services directly for MVC setup
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
        services.AddMvc().AddJsonOptions(options => {
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });

        // Integrate the SharpPagesFeature plugin
        app.UseSharpPagesFeature();

        // Configure logging based on debug mode
        var loggerFactory = new LoggerFactory();
        if (env.IsDevelopment())
        {
            // Set logging level for development
            loggerFactory.AddConsole(LogLevel.Debug);
            loggerFactory.AddDebug();
        }
        else
        {
            // Set logging level for production
            loggerFactory.AddConsole(LogLevel.Information);
        }
    }
}
