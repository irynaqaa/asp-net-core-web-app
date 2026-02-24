namespace WebApp.Services
{
    public interface IAuthEventHandler
    {
        void OnUserLogin(string userId);
        void OnUserLogout(string userId);
        void OnPasswordReset(string userId);
        void OnAccountCreation(string userId);
        void OnAccountDeletion(string userId);
    }
}