namespace WebApp.Models
{
    using System.Collections.Generic;

    public class UserSession
    {
        public string UserId { get; set; }
        public List<string> Roles { get; set; }

        public UserSession(string userId, List<string> roles)
        {
            UserId = userId;
            Roles = roles;
        }
    }
}