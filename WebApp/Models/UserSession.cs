using System;
using System.Collections.Generic;

namespace WebApp.Models
{
    public class UserSession
    {
        public string UserId { get; set; }
        public List<string> Roles { get; set; }
        public List<string> Permissions { get; set; }
        public bool IsAuthenticated { get; set; }

        public UserSession(string userId, List<string> roles, List<string> permissions, bool isAuthenticated)
        {
            UserId = userId;
            Roles = roles;
            Permissions = permissions;
            IsAuthenticated = isAuthenticated;
        }

        public bool CheckIfAuthenticated()
        {
            return IsAuthenticated;
        }

        public List<string> GetUserRoles()
        {
            return Roles;
        }
    }
}
