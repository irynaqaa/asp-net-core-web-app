namespace WebApp.Pages
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class LoggingTestModel : PageModel
    {
        private readonly ILogger<LoggingTestModel> _logger;

        public LoggingTestModel(ILogger<LoggingTestModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPostLogMessage()
        {
            var referrer = Request.Headers["Referer"].ToString();
            _logger.LogInformation("Test log message. Referrer: {Referrer}", referrer);
            return RedirectToPage();
        }
    }
}