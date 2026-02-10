using System;
using ServiceStack;
using ServiceStack.Auth;
using ServiceStack.Web;
using ServiceStack.Host;

namespace WebApp.ServiceStack.Auth
{
    public class AuditAuthEvents : AuthEvents
    {
        public override void OnAuthenticated(IRequest request, IAuthSession session, IServiceBase authService)
        {
            var authRepo = HostContext.AppHost.TryResolve<IAuthRepository>();
            if (authRepo == null) return;

            using (authRepo as IDisposable)
            {
                var user = authRepo.GetUserAuth(session, null) as CustomUser;
                if (user == null) return;
                user.ProfileUrl = session?.Meta?.GetValue("ProfileUrl") as string;
                user.LastLoginIp = request?.GetClientIpAddress();
                user.LastLoginDateUtc = DateTime.UtcNow;
                authRepo.SaveUserAuth(user);
            }
        }
    }
}