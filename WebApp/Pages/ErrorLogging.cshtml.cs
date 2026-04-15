namespace WebApp.Pages
{
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class ErrorLoggingModel : PageModel
    {
        private readonly ILoggingService _loggingService;

        public ErrorLoggingModel(ILoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public void OnGet()
        {
            SimulateError();
        }

        private void SimulateError()
        {
            try
            {
                throw new System.Exception("Simulated error for logging.");
            }
            catch (System.Exception ex)
            {
                _loggingService.AddSerilogWebError(ex);
            }
        }
    }
}