using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

namespace WebApp.Models
{
    public class RequestNumberEnricher : ILogEventEnricher
    {
        private const string PropertyName = "RequestNumber";
        private const string RequestNumberItemName = "RequestNumber";
        private static long LastRequestNumber;

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            if (logEvent == null) return;

            var httpContext = GetHttpContext();
            if (httpContext == null) return;

            if (!httpContext.Items.TryGetValue(RequestNumberItemName, out var requestNumber))
            {
                requestNumber = Interlocked.Increment(ref LastRequestNumber);
                httpContext.Items[RequestNumberItemName] = requestNumber;
            }

            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty(PropertyName, requestNumber));
        }

        private HttpContext GetHttpContext()
        {
            return new HttpContextAccessor().HttpContext;
        }
    }
}