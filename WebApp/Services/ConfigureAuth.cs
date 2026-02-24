namespace WebApp.Services
{
    using System;
    using ServiceStack;
    using ServiceStack.Auth;
    using ServiceStack.Logging;

    public class ConfigureAuth
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(ConfigureAuth));

        public void ConfigureAuth(IAppHost appHost)
        {
            try
            {
                appHost.RegisterAuthProvider();
                appHost.ConfigureOAuth();
                appHost.ConfigureJwt();
                appHost.RegisterValidator<CustomRegistrationValidator>();
                appHost.ConfigureSession<CustomUserSession>();
                appHost.SetSessionTimeout(TimeSpan.FromMinutes(30));
                appHost.ConfigureCookies("cookieName", "cookiePath", true);
                appHost.FinalizeAuthConfiguration();
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }
        }
    }
}