using System;
using System.Collections.Generic;

namespace WebApp.Models
{
    public class UserSessionViewModel
    {
        // Property to hold the user's display name
        public string Name { get; set; }

        // Additional properties for user attributes
        public IDictionary<string, string> Attributes { get; set; }

        // Property for user roles
        public IList<string> Roles { get; set; }

        // Property for user permissions
        public IList<string> Permissions { get; set; }

        // Property to maintain the state of the user session
        public UserSession UserSession { get; private set; }

        // Constructor
y        public UserSessionViewModel(UserSession userSession)
        {
            UserSession = userSession;
            Attributes = new Dictionary<string, string>();
            Roles = new List<string>();
            Permissions = new List<string>();
        }

        // Method to retrieve current user session data
        public UserSession GetCurrentSession()
        {
            return UserSession;
        }
    }

    public class UserSession
    {
        // Placeholder for user session details
        public Guid SessionId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
