namespace WebApp.Services
{
    public interface IAuthenticationService
    {
        Task NotifyServerOfLogout();
    }
}