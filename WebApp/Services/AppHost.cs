namespace WebApp.Services
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.Extensions.DependencyInjection;

    public class AppHost
    {
        public void Init(IApplicationBuilder app, IServiceCollection services)
        {
            ConfigureServices(services);
            ConfigureMiddleware(app);
            ConfigureRoutes(app);
            InitializeServices(services);
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<MyDbContext>(options => 
                options.UseSqlServer("YourConnectionString"));
            services.AddScoped<IMyService, MyService>();
            services.AddMemoryCache();
            // Add other services as needed
        }

        private void ConfigureMiddleware(IApplicationBuilder app)
        {
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        private void ConfigureRoutes(IApplicationBuilder app)
        {
            // Define additional routes if necessary
        }

        private void InitializeServices(IServiceCollection services)
        {
            // Initialize any required services
        }
    }
}