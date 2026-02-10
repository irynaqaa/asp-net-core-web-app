using Funq;
using ServiceStack.Auth;
using ServiceStack.Data;
using ServiceStack.OrmLite;

namespace WebApp.ServiceStack.Auth
{
    public static class AuthRepositoryRegistration
    {
        public static void Register(Container container)
        {
            var dbFactory = container.Resolve<IDbConnectionFactory>();
            var repo = new OrmLiteAuthRepository(dbFactory);
            repo.InitSchema();
            container.Register<IAuthRepository>(repo);
            container.Register<IDisposable>(repo);
        }
    }
}