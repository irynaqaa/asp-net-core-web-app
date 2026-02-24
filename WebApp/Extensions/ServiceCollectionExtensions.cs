namespace WebApp.Extensions
{
    using Microsoft.Extensions.DependencyInjection;

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMyService(this IServiceCollection services)
        {
            services.AddTransient<IMyService, MyService>();
            return services;
        }

        public static IServiceCollection AddAnotherService(this IServiceCollection services)
        {
            services.AddScoped<IAnotherService, AnotherService>();
            return services;
        }

        public static IServiceCollection AddSingletonService(this IServiceCollection services)
        {
            services.AddSingleton<ISingletonService, SingletonService>();
            return services;
        }
    }
}