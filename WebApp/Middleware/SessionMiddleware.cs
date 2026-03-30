using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebApp.Middleware
{
    public class SessionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SessionMiddleware> _logger;

        public SessionMiddleware(RequestDelegate next, ILogger<SessionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Session.IsAvailable && context.Session.IsNewSession)
            {
                // Log session initialization
                _logger.LogInformation("Initializing new session.");
                // Initialize session variables
                context.Session.SetString("SessionKey", "InitialValue");
                await SessionService.InitializeSession(context);
                // Appropriately manage session timeouts
                context.Session.SetInt32("TimeoutKey", 30); // Timeout in minutes
                _logger.LogInformation("Session initialized successfully.");
            }

            // Call the next middleware in the pipeline
            await _next(context);
        }
    }
}
