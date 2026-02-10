using ServiceStack.Auth;
using ServiceStack.Data;

namespace WebApp.Data
{
    public class OrmLiteAuthRepository : AuthRepositoryBase<CustomUser>
    {
        public OrmLiteAuthRepository(IDbConnectionFactory dbFactory) : base(dbFactory) { }

        public override CustomUser GetUserAuth(string userAuthId, IAuthSession session = null)
        {
            return base.GetUserAuth(userAuthId, session);
        }

        public override CustomUser GetUserAuthByUserName(string userName, IAuthSession session = null)
        {
            return base.GetUserAuthByUserName(userName, session);
        }

        public override CustomUser CreateUserAuth(IAuthSession authSession, string userName, string password, string email)
        {
            return base.CreateUserAuth(authSession, userName, password, email);
        }

        public override void AssignRoles(IUserAuth userAuth, string[] roles)
        {
            base.AssignRoles(userAuth, roles);
        }
    }
}