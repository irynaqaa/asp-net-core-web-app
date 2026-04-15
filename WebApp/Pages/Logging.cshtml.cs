namespace WebApp.Pages
{
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class LoggingModel : PageModel
    {
        private readonly ILogger<LoggingModel> _logger;

        public LoggingModel(ILogger<LoggingModel> logger)
        {
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            await LogUserAgentAsync();
        }

        public async Task OnPostAsync()
        {
            await LogUserAgentAsync();
        }

        private async Task LogUserAgentAsync()
        {
            var userAgent = Request.Headers["User-Agent"].ToString();
            _logger.LogInformation("User Agent: {UserAgent}", userAgent);
            await Task.CompletedTask;
        }
    }
}