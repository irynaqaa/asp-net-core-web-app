namespace WebApp.Middleware
{
    using Microsoft.AspNetCore.Http;
    using System.Threading.Tasks;

    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (!context.Session.TryGetValue("UserSession", out _))
            {
                var originalPath = context.Request.Path;
                var signInUrl = $"/Account/SignIn?returnUrl={originalPath}";
                context.Response.Redirect(signInUrl);
                return;
            }

            await _next(context);
        }
    }
}