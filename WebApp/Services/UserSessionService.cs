using Microsoft.AspNetCore.Http;
using System;

namespace WebApp.Services
{
    public class UserSessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserSessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool IsUserAuthenticated()
        {
            var context = _httpContextAccessor.HttpContext;
            return context != null && context.Session != null && context.Session.GetString("UserLoggedIn") != null;
        }

        public string GetAuthenticatedUserName()
        {
            var context = _httpContextAccessor.HttpContext;
            return context != null ? context.Session.GetString("UserName") : null;
        }
    }
}
