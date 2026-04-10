using System.Collections.Generic;

namespace WebApp.Models
{
    public class LogEvent
    {
        public Dictionary<string, object> Properties { get; private set; }
        public string RequestNumber { get; private set; }

        public LogEvent()
        {
            Properties = new Dictionary<string, object>();
        }

        public void Enrich(string requestNumber)
        {
            if (string.IsNullOrEmpty(requestNumber))
            {
                return;
            }

            RequestNumber = requestNumber;
            Properties["RequestNumber"] = RequestNumber;
        }
    }
}