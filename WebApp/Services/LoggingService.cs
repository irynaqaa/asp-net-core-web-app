using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Serilog.Events;
using System;

namespace WebApp.Services
{
    public class LoggingService
    {
        private readonly ILogger<LoggingService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private static Exception _lastLoggedError;

        public LoggingService(ILogger<LoggingService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public void Init()
        {
            // Initialization logic if needed
        }

        public void LogRequest(string method, string url, int statusCode, TimeSpan elapsed)
        {
            _logger.LogInformation("Request: {Method} {Url} responded with {StatusCode} in {Elapsed} ms", method, url, statusCode, elapsed.TotalMilliseconds);
        }

        public Exception GetLastSerilogWebError(HttpContext httpContext)
        {
            if (httpContext == null) return null;
            return _lastLoggedError;
        }

        public void LogException(Exception exception, HttpContext httpContext)
        {
            if (httpContext == null) throw new ArgumentNullException(nameof(httpContext));
            try
            {
                AddSerilogWebErrorInternal(exception, httpContext);
            }
            catch
            {
                // Handle logging exceptions gracefully
            }
        }

        private void AddSerilogWebErrorInternal(Exception exception, HttpContext httpContext)
        {
            _lastLoggedError = exception;
            httpContext.Items["LastError"] = exception;
            _logger.LogError(exception, "An error occurred");
        }

        public void EnrichLogEvent(ILogEvent logEvent)
        {
            if (logEvent == null) throw new ArgumentNullException(nameof(logEvent));
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.Request == null) return;

            var hostName = httpContext.Request.HttpContext.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrWhiteSpace(hostName)) return;

            logEvent.AddPropertyIfAbsent(new LogEventProperty("UserHostName", new ScalarValue(hostName)));
        }

        public void LogMessage(string message)
        {
            var filteredMessage = PasswordFilterService.Filter(message);
            _logger.LogInformation(filteredMessage);
        }
    }
}