namespace WebApp.Pages.Movies
{
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class IndexModel : PageModel
    {
        private readonly ILoggingService _loggingService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILoggingService loggingService, ILogger<IndexModel> logger)
        {
            _loggingService = loggingService;
            _logger = logger;
        }

        public void OnGet()
        {
            var rawUrl = Request.Path + Request.QueryString;
            var clientHostName = Request.HttpContext.Connection.RemoteIpAddress.ToString();
            _logger.LogInformation("Page accessed. Raw URL: {RawUrl}, Client Host Name: {ClientHostName}", rawUrl, clientHostName);
        }
    }
}