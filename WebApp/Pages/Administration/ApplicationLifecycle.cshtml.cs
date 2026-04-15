namespace WebApp.Pages.Administration
{
    using Microsoft.Extensions.Logging;
    using System;

    public class ApplicationLifecycleModel : IDisposable
    {
        private bool _disposed = false;
        private readonly ILogger<ApplicationLifecycleModel> _logger;

        public ApplicationLifecycleModel(ILogger<ApplicationLifecycleModel> logger)
        {
            _logger = logger;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                _logger?.LogInformation("Disposing resources.");
                _logger = null;
            }

            _disposed = true;
        }
    }
}