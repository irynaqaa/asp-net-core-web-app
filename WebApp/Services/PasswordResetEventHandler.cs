namespace WebApp.Services
{
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public interface IAuthEventHandler
    {
        Task OnPasswordReset(string userId, string email);
    }

    public class PasswordResetEventHandler : IAuthEventHandler
    {
        private readonly ILogger<PasswordResetEventHandler> _logger;

        public PasswordResetEventHandler(ILogger<PasswordResetEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task OnPasswordReset(string userId, string email)
        {
            _logger.LogInformation($"Password reset requested for user ID: {userId}, Email: {email}");
            await Task.CompletedTask;
        }
    }
}