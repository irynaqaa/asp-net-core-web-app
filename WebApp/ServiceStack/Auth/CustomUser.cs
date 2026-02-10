using System;
using ServiceStack.Auth;

namespace WebApp.ServiceStack.Auth
{
    public class CustomUser : UserAuth
    {
        public string? ProfileUrl { get; set; }
        public string? LastLoginIp { get; set; }
        public DateTime LastLoginDateUtc { get; set; }
    }
}