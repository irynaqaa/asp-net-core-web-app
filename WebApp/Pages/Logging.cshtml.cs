namespace WebApp.Pages
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class LoggingModel : PageModel
    {
        private readonly ILogger<LoggingModel> _logger;
        private readonly LoggingService _loggingService;

        public LoggingModel(ILogger<LoggingModel> logger, LoggingService loggingService)
        {
            _logger = logger;
            _loggingService = loggingService;
        }

        public IActionResult OnPostLog()
        {
            _logger.LogInformation("Log event from client: {ClientHostName}", HttpContext.Connection.RemoteIpAddress);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostLogActionAsync()
        {
            var userName = User.Identity.Name;
            await _loggingService.LogActionAsync(userName);
            return RedirectToPage();
        }
    }
}