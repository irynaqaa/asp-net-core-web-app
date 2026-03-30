using System;

namespace WebApp.Models
{
    public class SessionCleanupLog
    {
        public string SessionID { get; set; }
        public DateTime Timestamp { get; set; }
        public string Message { get; set; }
    }
}
