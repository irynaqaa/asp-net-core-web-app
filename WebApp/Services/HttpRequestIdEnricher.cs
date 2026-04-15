using System;
using Microsoft.AspNetCore.Http;

namespace WebApp.Services
{
    public static class HttpRequestIdEnricher
    {
        private const string RequestIdKey = "RequestId";

        public static Guid? TryGetCurrentHttpRequestId(IHttpContextAccessor httpContextAccessor)
        {
            var context = httpContextAccessor.HttpContext;
            if (context == null)
            {
                return null;
            }

            if (!context.Items.TryGetValue(RequestIdKey, out var requestIdObj) || requestIdObj is not Guid requestId)
            {
                requestId = Guid.NewGuid();
                context.Items[RequestIdKey] = requestId;
            }

            return requestId;
        }
    }
}