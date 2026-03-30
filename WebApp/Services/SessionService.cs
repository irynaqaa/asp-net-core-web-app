using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace WebApp.Services
{
    public class SessionService : ISessionService
    {
        private readonly ILogger<SessionService> _logger;

        public SessionService(ILogger<SessionService> logger)
        {
            _logger = logger;
        }

        public void InitializeSession(HttpContext context)
        {
            try
            {
                context.Session.SetString("UserId", "");    // Set user ID
                context.Session.SetString("UserRole", "");  // Set user role
                context.Session.SetString("SessionId", Guid.NewGuid().ToString());  // Generate new session ID
                context.Session.SetString("StartTime", DateTime.UtcNow.ToString());   // Set start time

                // Log session start
                string sessionId = context.Session.GetString("SessionId");
                LogSessionStart(sessionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing session.");
            }
        }

        public void CleanupSession(string sessionId, HttpContext context)
        {
            try
            {
                // Retrieve user data associated with the session ID (if applicable)
                // Assume a service or a database call to get user data by sessionId here

                // Clear session variables
                context.Session.Remove("UserId");
                context.Session.Remove("UserRole");
                context.Session.Remove("SessionId");
                context.Session.Remove("StartTime");

                // Log session end
                _logger.LogInformation($"Session {sessionId} ended.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up session.");
            }
        }

        private void LogSessionStart(string sessionId)
        {
            _logger.LogInformation($"Session {sessionId} started.");
        }
    }
}
