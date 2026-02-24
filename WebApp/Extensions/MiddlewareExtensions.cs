namespace WebApp.Extensions
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomErrorHandling(this IApplicationBuilder builder)
        {
            return builder.Use(async (context, next) =>
            {
                try
                {
                    await next.Invoke();
                }
                catch (Exception ex)
                {
                    var logger = context.RequestServices.GetService<ILogger<MiddlewareExtensions>>();
                    logger.LogError(ex, "An error occurred while processing the request.");
                    context.Response.StatusCode = 500;
                    await context.Response.WriteAsync("An unexpected error occurred.");
                }
            });
        }

        public static IApplicationBuilder UseCustomLogging(this IApplicationBuilder builder)
        {
            return builder.Use(async (context, next) =>
            {
                var logger = context.RequestServices.GetService<ILogger<MiddlewareExtensions>>();
                logger.LogInformation("Handling request: {Method} {Path}", context.Request.Method, context.Request.Path);
                await next.Invoke();
                logger.LogInformation("Finished handling request.");
            });
        }

        public static void AddCustomAuthentication(this IServiceCollection services)
        {
            services.AddAuthentication("YourScheme")
                .AddScheme<AuthenticationSchemeOptions, YourAuthenticationHandler>("YourScheme", null);
        }
    }
}