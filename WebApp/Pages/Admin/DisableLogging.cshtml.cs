namespace WebApp.Pages.Admin
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using WebApp.Services;

    public class DisableLoggingModel : PageModel
    {
        private readonly LoggingService _loggingService;

        public DisableLoggingModel(LoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public IActionResult OnPost()
        {
            _loggingService.Disable();
            return RedirectToPage("Index");
        }
    }
}