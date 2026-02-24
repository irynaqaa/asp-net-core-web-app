namespace WebApp.Services
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;

    public class OnAuthenticatedService
    {
        private readonly ILogger<OnAuthenticatedService> _logger;
        private readonly IUserRepository _userRepository;

        public OnAuthenticatedService(ILogger<OnAuthenticatedService> logger, IUserRepository userRepository)
        {
            _logger = logger;
            _userRepository = userRepository;
        }

        public async Task OnAuthenticated(User user, string ipAddress)
        {
            if (user == null)
            {
                _logger.LogError($"User authentication failed. User is null. IP Address: {ipAddress}, Timestamp: {DateTime.UtcNow}");
                return;
            }

            user.LastLoginIp = ipAddress;
            user.LastLoginDate = DateTime.UtcNow;

            await _userRepository.UpdateUserAsync(user);

            _logger.LogInformation($"User authenticated successfully. User ID: {user.Id}, IP Address: {ipAddress}, Timestamp: {DateTime.UtcNow}");
        }
    }

    public interface IUserRepository
    {
        Task UpdateUserAsync(User user);
    }

    public class User
    {
        public string Id { get; set; }
        public string LastLoginIp { get; set; }
        public DateTime LastLoginDate { get; set; }
        public string ProfileUrl { get; set; }
    }
}