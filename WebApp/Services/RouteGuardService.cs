namespace WebApp.Services
{
    using Microsoft.AspNetCore.Http;
    using System;

    public class RouteGuardService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RouteGuardService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string CheckAuthentication(string targetRoute, string currentRoute, Func<string, string> callback)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null || !context.User.Identity.IsAuthenticated)
            {
                var signInUrl = $"/Account/SignIn?returnUrl={Uri.EscapeDataString(targetRoute)}";
                return signInUrl;
            }
            return callback?.Invoke(currentRoute) ?? string.Empty;
        }
    }
}