namespace WebApp.Configuration
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.DependencyInjection;
    using YourNamespace.HostConfig;

    public class ConfigureHost
    {
        public static void Configure(IHostBuilder hostBuilder)
        {
            hostBuilder.ConfigureServices((context, services) =>
            {
                var hostConfig = HostConfig.Instance;
                hostConfig.DebugMode = true;
                hostConfig.WebHostPhysicalPath = context.HostingEnvironment.ContentRootPath + "/wwwroot";
                hostConfig.AddRedirectParamsToQueryString = true;
                hostConfig.SecureCookies = true;
                hostConfig.UseCamelCase = true;

                services.AddSharpPagesFeature();
            });
        }
    }
}