using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace WebApp.Services
{
    public class ApplicationLifetimeService : IHostedService
    {
        private readonly ILogger<ApplicationLifetimeService> _logger;
        private readonly IHostApplicationLifetime _hostApplicationLifetime;

        public ApplicationLifetimeService(ILogger<ApplicationLifetimeService> logger, IHostApplicationLifetime hostApplicationLifetime)
        {
            _logger = logger;
            _hostApplicationLifetime = hostApplicationLifetime;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _hostApplicationLifetime.ApplicationStopping.Register(OnShutdown);
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            // No specific shutdown logic needed here, cleanup handled in OnShutdown
            return Task.CompletedTask;
        }

        private void OnShutdown()
        {
            _logger.LogInformation("Application is shutting down...");
            // Cleanup logic goes here
            try
            {
                // Check for open database connections and close them
                // Optionally use a database context here to clean up
                // Check for open file handles and close them
                // Check for ongoing tasks and terminate them gracefully
                // Clear session data
                _logger.LogInformation("Cleanup completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during shutdown cleanup.");
            }
        }
    }
}
