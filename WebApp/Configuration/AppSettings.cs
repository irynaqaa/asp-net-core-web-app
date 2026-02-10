using System.Collections.Generic;

namespace WebApp.Configuration
{
    public class AppSettings
    {
        public string AdminEmail { get; set; }
        public string AdminDisplayName { get; set; }
        public string AdminPassword { get; set; }
        public IEnumerable<string> AdminRoles { get; set; }
    }
}