using System;
using System.Net;
using WebApp.Services;

namespace WebApp.Models
{
    public class CustomVisitCommand
    {
        private readonly Action<string> _originalFn;
        private readonly ILogger _logger;

        public CustomVisitCommand(Action<string> originalFn, ILogger logger)
        {
            _originalFn = originalFn;
            _logger = logger;
        }

        public void OverwriteVisit(string url, object options)
        {
            if (!IsValidUrl(url))
            {
                throw new ArgumentException("Invalid URL format.");
            }
        // Additional implementation can be added here if required.

            _logger.LogVisit(url);
            _originalFn(url);

            // Execute post-visit actions if any
            ExecutePostVisitActions(options);
        }

        private bool IsValidUrl(string url)
        {
            return Uri.IsWellFormedUriString(url, UriKind.Absolute);
        }

        private void ExecutePostVisitActions(object options)
        {
            if (options is Action postVisitAction) {
                postVisitAction();
            }
            
        }
    }
}
