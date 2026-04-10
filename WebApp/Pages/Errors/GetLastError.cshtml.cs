namespace WebApp.Pages.Errors
{
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class GetLastErrorModel : PageModel
    {
        private readonly ILogger<GetLastErrorModel> _logger;

        public GetLastErrorModel(ILogger<GetLastErrorModel> logger)
        {
            _logger = logger;
        }

        public string LastErrorMessage { get; private set; }

        public void OnGet()
        {
            try
            {
                LastErrorMessage = HttpContext.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error?.Message;
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving the last error message.");
                LastErrorMessage = "An error occurred while retrieving the last error message.";
            }
        }
    }
}