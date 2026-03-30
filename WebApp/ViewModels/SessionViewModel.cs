using System;

namespace WebApp.ViewModels
{
    public class SessionViewModel
    {
        public Guid UserId { get; set; }
        public string UserRole { get; set; }
        public Guid SessionId { get; set; }
        public DateTime StartTime { get; set; }
    }
}
