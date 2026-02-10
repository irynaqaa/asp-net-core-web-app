using System.Reflection;
using Funq;
using Microsoft.AspNetCore.Builder;
using ServiceStack;
using ServiceStack.Auth;
using ServiceStack.Web;
using ServiceStack.Plugin;

namespace WebApp.ServiceStack
{
    public class AppHost : AppHostBase
    {
        public static AppHost Instance { get; private set; }

        public AppHost() : base("WebAppHost", Assembly.GetExecutingAssembly())
        {
        }

        public override void Configure(Container container)
        {
            container.Register<IAuthEvents>(c => new AuditAuthEvents());
            AuthRepositoryRegistration.Register(container);
            AuthFeatureConfig.ConfigureAuthFeature(container);
            Plugins.Add(new CorsFeature());
            Plugins.Add(new RequestLogsFeature());
        }

        public static void Configure(IApplicationBuilder app)
        {
            Instance = new AppHost();
            Instance.Init();
            app.UseServiceStack(Instance);
        }

        public static Container GetContainer()
        {
            return Instance?.Container;
        }
    }
}