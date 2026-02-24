namespace WebApp.Services
{
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public interface IAuthEventHandler
    {
        Task OnAccountCreation(string userId, string email);
    }

    public class AccountCreationEventHandler : IAuthEventHandler
    {
        private readonly ILogger<AccountCreationEventHandler> _logger;

        public AccountCreationEventHandler(ILogger<AccountCreationEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task OnAccountCreation(string userId, string email)
        {
            _logger.LogInformation("Account created: UserId = {UserId}, Email = {Email}", userId, email);
            await Task.CompletedTask;
        }
    }
}