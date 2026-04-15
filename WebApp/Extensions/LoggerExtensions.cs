using System;
using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Configuration;

namespace WebApp.Extensions
{
    public static class LoggerExtensions
    {
        public static LoggerConfiguration EnrichWithHttpRequestId(this LoggerConfiguration loggerConfiguration)
        {
            if (loggerConfiguration == null)
            {
                throw new ArgumentNullException(nameof(loggerConfiguration));
            }

            var httpContext = new HttpContextAccessor().HttpContext;
            string requestId = httpContext?.Request.Headers["Request-Id"].ToString();

            return loggerConfiguration.Enrich.With(new HttpRequestIdEnricher(requestId));
        }
    }

    public class HttpRequestIdEnricher : ILogEventEnricher
    {
        private readonly string _requestId;

        public HttpRequestIdEnricher(string requestId)
        {
            _requestId = requestId;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("RequestId", _requestId));
        }
    }
}