using System.Collections.Generic;

namespace YourNamespace.Models
{
    public class UserSession
    {
        public string UserName { get; set; }
        public bool IsAuthenticated { get; set; }
        public List<string> Roles { get; set; }

        public UserSession()
        {
            Roles = new List<string>();
        }

        public bool CheckIfAuthenticated()
        {
            return IsAuthenticated;
        }

        public bool CheckIfUserHasRole(string role)
        {
            return Roles.Contains(role);
        }
    }
}
