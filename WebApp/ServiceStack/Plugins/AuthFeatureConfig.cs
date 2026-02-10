using Funq;
using ServiceStack;
using ServiceStack.Auth;

namespace WebApp.ServiceStack.Plugins
{
    public static class AuthFeatureConfig
    {
        public static void ConfigureAuthFeature(Container container)
        {
            var authFeature = new AuthFeature(
                () => new AuthUserSession(),
                new IAuthProvider[]
                {
                    new CredentialsAuthProvider()
                })
            {
                AuthEvents = container.Resolve<IAuthEvents>(),
                IncludeRolesInAuthenticateResponse = true,
                HtmlRedirect = "/login.html"
            };

            container.Register<IPlugin>(authFeature);
        }
    }
}