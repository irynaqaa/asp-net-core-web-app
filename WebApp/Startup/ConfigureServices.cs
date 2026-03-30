using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace WebApp.Startup
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Add MVC services to the services collection
            services.AddControllersWithViews()
                .AddJsonOptions(options =>
                {
                    // Configure JSON options to use camel case naming conventions
                    options.JsonSerializerOptions.PropertyNamingPolicy = 
                        System.Text.Json.JsonNamingPolicy.CamelCase;
                });

            // Setup cookie policies to ensure cookies are secure
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            // Register any additional services or middleware as needed
            // Example: services.AddAuthentication();

            // Set application name and web host physical path if necessary
            services.AddApplicationInsightsTelemetry(); // Example for setting up App Insights
            services.Configure<KestrelServerOptions>(options =>
            {
                options.ApplicationName = "Your Application Name";
                options.WebRootPath = "/path/to/your/webroot";
            });
        }
    }
}
