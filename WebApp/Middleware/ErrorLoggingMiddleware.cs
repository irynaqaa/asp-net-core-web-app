using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace WebApp.Middleware
{
    public class ErrorLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorLoggingMiddleware> _logger;

        public ErrorLoggingMiddleware(RequestDelegate next, ILogger<ErrorLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception has occurred while processing the request.");
                AddSerilogWebError(context, ex);
                throw;
            }
        }

        private void AddSerilogWebError(HttpContext context, Exception ex)
        {
            // Implementation of logging the error details using the logging service
            var errorLoggingService = context.RequestServices.GetService(typeof(ErrorLoggingService)) as ErrorLoggingService;
            errorLoggingService?.LogError(context, ex);
        }
    }
}