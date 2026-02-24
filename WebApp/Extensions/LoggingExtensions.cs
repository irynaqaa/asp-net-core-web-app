namespace WebApp.Extensions
{
    using Microsoft.Extensions.Logging;

    public static class LoggingExtensions
    {
        public static void LogAuthenticationSuccess(this ILogger logger, string userName)
        {
            logger.LogInformation("Authentication succeeded for user: {UserName}", userName);
        }

        public static void LogAuthenticationError(this ILogger logger, string userName, string errorMessage)
        {
            logger.LogError("Authentication failed for user: {UserName}. Error: {ErrorMessage}", userName, errorMessage);
        }
    }
}