namespace WebApp.Attributes
{
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Http;
    using System;

    [AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class RoleAuthorizationAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _requiredRole;

        public RoleAuthorizationAttribute(string requiredRole)
        {
            _requiredRole = requiredRole;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (!user.Identity.IsAuthenticated)
            {
                context.Result = new RedirectToActionResult("SignIn", "Account", null);
                return;
            }

            if (!user.IsInRole(_requiredRole))
            {
                context.Result = new RedirectToActionResult("Forbidden", "Account", null);
                return;
            }
        }
    }
}