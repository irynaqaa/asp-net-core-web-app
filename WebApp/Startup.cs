using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

namespace WebApp
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Create an instance of the AppHost class and call its Init method
            var appHost = new AppHost();
            appHost.Init();

            // Register required services
            services.AddHostedService<ApplicationLifetimeService>();
            services.AddSession(options => {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            services.AddControllersWithViews(); // Ensure MVC services are added
            // Configure authentication services here (Identity or custom session management)
            // Example: services.AddIdentity<YourUserClass, YourRoleClass>()...
            // Add logging services
            services.AddLogging();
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

            // Configure middleware components
            app.UseMiddleware<ErrorHandlingMiddleware>();
            app.UseSession();
            // Setup authentication middleware

            app.UseRouting();
            // Add route configuration
            app.UseEndpoints(endpoints => {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            // Ensure security measures are in place
            // Ensure the application can handle concurrent requests efficiently
        }
    }
}
