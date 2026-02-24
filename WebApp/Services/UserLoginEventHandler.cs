namespace WebApp.Services
{
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public interface IAuthEventHandler
    {
        Task OnUserLogin(string userId);
    }

    public class UserLoginEventHandler : IAuthEventHandler
    {
        private readonly ILogger<UserLoginEventHandler> _logger;

        public UserLoginEventHandler(ILogger<UserLoginEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task OnUserLogin(string userId)
        {
            _logger.LogInformation($"User with ID {userId} has logged in.");
            await Task.CompletedTask;
        }
    }
}