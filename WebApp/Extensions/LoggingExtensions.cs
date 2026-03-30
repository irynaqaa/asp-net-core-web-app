using Microsoft.Extensions.Logging;

namespace WebApp.Extensions
{
    public static class LoggingExtensions
    {
        public static void LogShutdown(this ILogger logger, string message)
        {
            string formattedMessage = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] Shutdown: {message}";
            logger.LogInformation(formattedMessage);
        }
    }
}
