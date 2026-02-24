namespace WebApp.Middleware
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    public class RoleAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RoleAuthorizationMiddleware> _logger;

        public RoleAuthorizationMiddleware(RequestDelegate next, ILogger<RoleAuthorizationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                if (!context.User.Identity.IsAuthenticated)
                {
                    var returnUrl = context.Request.Path + context.Request.QueryString;
                    context.Response.Redirect($"/Account/SignIn?returnUrl={Uri.EscapeDataString(returnUrl)}");
                    return;
                }

                var requiredRole = context.Items["RequiredRole"]?.ToString();
                if (!string.IsNullOrEmpty(requiredRole) && !context.User.IsInRole(requiredRole))
                {
                    context.Response.Redirect($"/Account/Forbidden?requiredRole={Uri.EscapeDataString(requiredRole)}");
                    return;
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred in RoleAuthorizationMiddleware.");
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            }
        }
    }
}