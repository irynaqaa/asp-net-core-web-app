using System;
using System.Collections.Generic;
using System.IO;

namespace WebApp.Services
{
    public class VisitLogService
    {
        private readonly string logFilePath;

        public VisitLogService(string logFilePath)
        {
            this.logFilePath = logFilePath;
        }

        public void LogVisitAttempt(string userId, DateTime visitTime)
        {
            LogEntry("Visit Attempt", userId, visitTime);
        }

        public void LogVisitSuccess(string userId, DateTime visitTime)
        {
            LogEntry("Visit Success", userId, visitTime);
        }

        public void LogVisitFailure(string userId, DateTime visitTime, string errorMessage)
        {
            LogEntry("Visit Failure", userId, visitTime, errorMessage);
        }

        private void LogEntry(string action, string userId, DateTime visitTime, string errorMessage = null)
        {
            var logMessage = $"[{visitTime.ToString("o")}] {action}: UserId = {userId}"; 
            if (errorMessage != null)
            {
                logMessage += $", Error = {errorMessage}";
            }

            File.AppendAllText(logFilePath, logMessage + Environment.NewLine);
        }
    }
}
