namespace WebApp.Services

using Microsoft.Extensions.Logging;

public interface IAuthEventHandler
{
    void OnAccountDeletion(string userId);
}

public class AccountDeletionEventHandler : IAuthEventHandler
{
    private readonly ILogger<AccountDeletionEventHandler> _logger;

    public AccountDeletionEventHandler(ILogger<AccountDeletionEventHandler> logger)
    {
        _logger = logger;
    }

    public void OnAccountDeletion(string userId)
    {
        _logger.LogInformation($"Account with ID {userId} has been deleted.");
    }
}