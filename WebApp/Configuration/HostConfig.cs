namespace WebApp.Configuration
{
    using System;
    using System.IO;

    public class HostConfig
    {
        private static readonly Lazy<HostConfig> instance = new Lazy<HostConfig>(() => new HostConfig());

        public static HostConfig Instance => instance.Value;

        public bool DebugMode { get; set; } = false;
        public string WebHostPhysicalPath { get; set; } = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        public bool AddRedirectParamsToQueryString { get; set; } = false;
        public bool SecureCookies { get; set; } = true;
        public bool UseCamelCase { get; set; } = true;

        private HostConfig()
        {
        }
    }
}