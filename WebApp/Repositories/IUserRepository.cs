namespace WebApp.Repositories
{
    public interface IUserRepository
    {
        Task<bool> UpdateUserAsync(User user);
    }
}