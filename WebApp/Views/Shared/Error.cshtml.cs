namespace WebApp.Views.Shared
{
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class ErrorModel : PageModel
    {
        private readonly ILogger<ErrorModel> _logger;

        public string RequestId { get; set; }
        public string ErrorMessage { get; set; }

        public ErrorModel(ILogger<ErrorModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            RequestId = HttpContext.TraceIdentifier;
            ErrorMessage = "An error occurred while processing your request.";
            _logger.LogError($"Error occurred with Request ID: {RequestId}");
        }
    }
}