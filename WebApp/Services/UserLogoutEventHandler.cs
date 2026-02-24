namespace WebApp.Services
{
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public interface IAuthEventHandler
    {
        Task OnUserLogout(string userId);
    }

    public class UserLogoutEventHandler : IAuthEventHandler
    {
        private readonly ILogger<UserLogoutEventHandler> _logger;

        public UserLogoutEventHandler(ILogger<UserLogoutEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task OnUserLogout(string userId)
        {
            _logger.LogInformation($"User with ID {userId} has logged out.");
            await Task.CompletedTask;
        }
    }
}