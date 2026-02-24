namespace WebApp.Middleware
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using System.Diagnostics;
    using System.Threading.Tasks;

    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var requestPath = context.Request.Path;

            _logger.LogInformation($"Incoming request: {requestPath}");

            await _next(context);

            stopwatch.Stop();
            var responseStatusCode = context.Response.StatusCode;

            _logger.LogInformation($"Outgoing response: {responseStatusCode} for {requestPath} in {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}