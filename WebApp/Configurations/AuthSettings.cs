namespace WebApp.Configurations
{
    public class AuthSettings
    {
        public int SessionTimeout { get; set; }
        public string CookieName { get; set; }
        public bool IsCookieHttpOnly { get; set; }
        public bool IsCookieSecure { get; set; }

        public void LoadSettings(IConfiguration configuration)
        {
            SessionTimeout = configuration.GetValue<int>("AuthSettings:SessionTimeout");
            CookieName = configuration.GetValue<string>("AuthSettings:CookieName");
            IsCookieHttpOnly = configuration.GetValue<bool>("AuthSettings:IsCookieHttpOnly");
            IsCookieSecure = configuration.GetValue<bool>("AuthSettings:IsCookieSecure");
        }
    }
}