using System;
using System.Collections.Generic;

namespace YourProjectNamespace.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }

        private List<string> users;

        public Role()
        {
            users = new List<string>();
        }

        public void AddUser(string username)
        {
            if (!users.Contains(username))
            {
                users.Add(username);
            }
        }

        public void RemoveUser(string username)
        {
            if (users.Contains(username))
            {
                users.Remove(username);
            }
        }
    }
}
