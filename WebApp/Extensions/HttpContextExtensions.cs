using System;
using Microsoft.AspNetCore.Http;

namespace WebApp.Extensions
{
    public static class HttpContextExtensions
    {
        public static Exception GetLastSerilogWebError(this HttpContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            return GetLastSerilogWebErrorInternal(context);
        }

        internal static Exception GetLastSerilogWebErrorInternal(HttpContext context)
        {
            if (context.Items.TryGetValue("LastSerilogWebError", out var error) && error is Exception exception)
            {
                return exception;
            }
            return null;
        }
    }
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging(config =>
        {
            config.AddSerilog();
        });
        services.AddRazorPages();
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
        app.UseAuthorization();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapRazorPages();
        });
    }
}