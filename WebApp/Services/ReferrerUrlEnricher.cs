using System;
using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

namespace WebApp.Services
{
    public class ReferrerUrlEnricher : ILogEventEnricher
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReferrerUrlEnricher(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var referrerUrl = _httpContextAccessor.HttpContext?.Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referrerUrl))
            {
                logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ReferrerUrl", referrerUrl));
            }
        }
    }
}