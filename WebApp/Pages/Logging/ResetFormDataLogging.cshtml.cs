namespace WebApp.Pages.Logging
{
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.DependencyInjection;

    public class ResetFormDataLoggingModel : PageModel
    {
        private readonly LoggingConfiguration _loggingConfiguration;

        public ResetFormDataLoggingModel(LoggingConfiguration loggingConfiguration)
        {
            _loggingConfiguration = loggingConfiguration;
        }

        public void OnGet()
        {
            ResetFormDataLogging();
        }

        private void ResetFormDataLogging()
        {
            _loggingConfiguration.Property1 = default;
            _loggingConfiguration.Property2 = default;
            _loggingConfiguration.Property3 = default;
            // Add additional properties as needed
        }
    }
}