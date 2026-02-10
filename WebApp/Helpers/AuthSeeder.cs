using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace WebApp.Helpers
{
    public class AuthSeeder
    {
        private readonly IAuthRepository _authRepo;

        public AuthSeeder(IAuthRepository authRepo)
        {
            _authRepo = authRepo;
        }

        public async Task SeedAsync()
        {
            using var repo = _authRepo;

            const string adminEmail = "admin@example.com";
            const string adminDisplayName = "Administrator";
            const string adminPassword = "admin123";
            IEnumerable<string> adminRoles = new[] { "Admin" };

            CreateUserIfNotExists(repo, adminEmail, adminDisplayName, adminPassword, adminRoles);
            await Task.CompletedTask;
        }

        private void CreateUserIfNotExists(IAuthRepository authRepo, string email, string displayName, string password, IEnumerable<string> roles)
        {
            var existingUser = authRepo.GetUserAuthByUserName(email);
            if (existingUser != null)
                return;

            var newUser = new CustomUser
            {
                Email = email,
                UserName = email,
                DisplayName = displayName
            };

            var createdUser = authRepo.CreateUserAuth(newUser, password);
            authRepo.AssignRoles(createdUser, roles);
        }
    }

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAuthSeeder(this IServiceCollection services)
        {
            services.AddScoped<AuthSeeder>();
            return services;
        }
    }
}