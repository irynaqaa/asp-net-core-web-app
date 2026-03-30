using System;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class SessionLog
    {
        [Key]
        public int Id { get; set; }

        public string SessionId { get; set; }

        public DateTime Timestamp { get; set; }

        public string Message { get; set; }
    }
}
