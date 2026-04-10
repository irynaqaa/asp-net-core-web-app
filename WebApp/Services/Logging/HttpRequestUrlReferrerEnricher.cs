using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

namespace WebApp.Services.Logging
{
    public class HttpRequestUrlReferrerEnricher : ILogEventEnricher
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpRequestUrlReferrerEnricher(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var referrer = _httpContextAccessor.HttpContext?.Request.Headers["Referer"].ToString();
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("UrlReferrer", referrer));
        }
    }
}