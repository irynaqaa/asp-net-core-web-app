using System;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace WebApp.Configuration
{
    public class AuthenticationFeatureConfigurator : IConfigureOptions<CookieAuthenticationOptions>
    {
        private readonly ILogger<AuthenticationFeatureConfigurator> _logger;
        private readonly IServiceProvider _serviceProvider;

        public AuthenticationFeatureConfigurator(ILogger<AuthenticationFeatureConfigurator> logger = null, IServiceProvider serviceProvider = null)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public void Configure(CookieAuthenticationOptions options)
        {
            if (options == null)
                throw new InvalidOperationException("AuthenticationFeature must be registered before calling BeforePluginsLoaded.");

            var postAuthEvent = new PostAuthenticationEvent();
            options.Events = postAuthEvent;

            if (_logger != null)
            {
                try
                {
                    _logger.LogInformation("Custom PostAuthenticationEvent registered with AuthenticationFeature.");
                }
                catch
                {
                }
            }
        }
    }
}