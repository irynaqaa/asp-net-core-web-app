namespace WebApp.Models
{
    public class AuthenticateResponse
    {
        public string SessionId { get; set; }
        public string UserId { get; set; }

        public AuthenticateResponse(string sessionId, string userId)
        {
            SessionId = sessionId;
            UserId = userId;
        }
    }
}