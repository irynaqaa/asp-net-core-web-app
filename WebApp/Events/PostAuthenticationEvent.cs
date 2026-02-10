using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.Tasks;

namespace WebApp.Events
{
    public class PostAuthenticationEvent : CookieAuthenticationEvents
    {
        public PostAuthenticationEvent() : base()
        {
        }

        public override Task SignedIn(CookieSignedInContext context)
        {
            return base.SignedIn(context);
        }

        public override Task ValidatePrincipal(CookieValidatePrincipalContext context)
        {
            return base.ValidatePrincipal(context);
        }

        public override Task SigningOut(CookieSigningOutContext context)
        {
            return base.SigningOut(context);
        }
    }
}