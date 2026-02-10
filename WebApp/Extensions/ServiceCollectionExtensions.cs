using System;
using System.Linq;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ServiceStack.Auth;
using ServiceStack.OrmLite;
using ServiceStack.OrmLite.SqlServer;

namespace WebApp.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddAuthInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            var connectionString = config.GetConnectionString("Default");
            services.AddSingleton(new OrmLiteConnectionFactory(connectionString, SqlServerDialect.Provider));
            services.AddScoped<IAuthRepository, OrmLiteAuthRepository>();
            services.AddScoped<AuthSeeder>();
        }

        public static IServiceCollection AddPostAuthenticationEvent(this IServiceCollection services)
        {
            var hasAuth = services.Any(s =>
                s.ServiceType == typeof(IAuthenticationSchemeProvider) ||
                s.ServiceType == typeof(AuthenticationOptions));

            if (!hasAuth)
                throw new InvalidOperationException("AuthenticationFeature must be registered before calling BeforePluginsLoaded.");

            services.AddSingleton<IConfigureOptions<CookieAuthenticationOptions>, AuthenticationFeatureConfigurator>();
            return services;
        }
    }
}