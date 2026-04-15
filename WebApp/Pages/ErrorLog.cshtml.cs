namespace WebApp.Pages
{
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class ErrorLogModel : PageModel
    {
        private readonly LoggingService _loggingService;

        public ErrorLogModel(LoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public string ErrorLog { get; set; }

        public async Task OnGetAsync()
        {
            ErrorLog = await _loggingService.GetLastSerilogWebError();
        }
    }
}