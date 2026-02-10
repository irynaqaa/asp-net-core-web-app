using System;
using System.Linq;
using ServiceStack;
using ServiceStack.Auth;
using ServiceStack.Funq;
using ServiceStack.Logging;

namespace MyApp
{
    public class Configure
    {
        private const string AdminUserName = "admin";
        private const string AdminPassword = "admin";
        private const string AdminEmail = "admin@example.com";
        private static readonly string[] AdminRoles = { "Admin" };

        private static readonly ILog Log = LogManager.GetLogger(typeof(Configure));

        public void Configure(IAppHost host)
        {
            try
            {
                Log.Debug("Configure: Starting AuthRepository configuration.");

                RegisterAuthRepository(host);
                CreateSchema(host);
                SeedAdminUser(host);
                AddPostAuthenticateEvent(host);

                Log.Debug("Configure: Completed AuthRepository configuration.");
            }
            catch (Exception ex)
            {
                Log.Error("Configure: Error during AuthRepository configuration.", ex);
                throw;
            }
        }

        private void RegisterAuthRepository(IAppHost host)
        {
            Log.Debug("Configure: Registering InMemoryAuthRepository singleton.");
            host.Container.Register<IAuthRepository>(c =>
                new InMemoryAuthRepository<CustomUser, UserAuthDetails>())
                .ReusedWithin(ReuseScope.Container);
        }

        private void CreateSchema(IAppHost host)
        {
            Log.Debug("Configure: Creating AuthRepository schema.");
            var authRepo = host.TryResolve<IAuthRepository>();
            if (authRepo == null)
                throw new InvalidOperationException("AuthRepository could not be resolved.");

            authRepo.CreateSchema();
        }

        private void SeedAdminUser(IAppHost host)
        {
            Log.Debug("Configure: Seeding admin user.");
            var authRepo = host.TryResolve<IAuthRepository>();
            if (authRepo == null)
                throw new InvalidOperationException("AuthRepository could not be resolved.");

            var existing = authRepo.GetUserAuthByUserName(AdminUserName);
            if (existing != null)
            {
                Log.Debug("Configure: Admin user already exists.");
                return;
            }

            var adminUser = new CustomUser
            {
                UserName = AdminUserName,
                Email = AdminEmail,
                DisplayName = "Administrator"
            };

            var userAuth = authRepo.CreateUserAuth(adminUser, AdminPassword);
            authRepo.AssignRoles(userAuth, AdminRoles);
            Log.Debug("Configure: Admin user created and roles assigned.");
        }

        private void AddPostAuthenticateEvent(IAppHost host)
        {
            Log.Debug("Configure: Adding CustomPostAuthenticateEvent to AuthFeature.");
            var authFeature = host.Plugins.FirstOrDefault(p => p is AuthFeature) as AuthFeature;
            if (authFeature == null)
                throw new InvalidOperationException("AuthFeature plugin not found.");

            authFeature.AuthEvents.Add(new CustomPostAuthenticateEvent());
            Log.Debug("Configure: CustomPostAuthenticateEvent added.");
        }
    }
}