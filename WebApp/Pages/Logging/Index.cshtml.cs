namespace WebApp.Pages.Logging
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using System.Threading.Tasks;

    public class IndexModel : PageModel
    {
        private readonly LoggingService _loggingService;
        private readonly LoggingConfiguration _loggingConfiguration;

        public IndexModel(LoggingService loggingService, LoggingConfiguration loggingConfiguration)
        {
            _loggingService = loggingService;
            _loggingConfiguration = loggingConfiguration;
        }

        [BindProperty]
        public string RequestFilter { get; set; }

        public void OnGet()
        {
            // Load existing logging configuration
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _loggingService.UpdateLoggingConfiguration(RequestFilter);
            return RedirectToPage();
        }

        public IActionResult OnPostReset()
        {
            _loggingConfiguration.ResetToDefaults();
            return RedirectToPage();
        }

        public IActionResult OnPostEnable()
        {
            _loggingConfiguration.EnableLogging();
            return RedirectToPage();
        }

        public IActionResult OnPostDisable()
        {
            _loggingConfiguration.DisableLogging();
            return RedirectToPage();
        }
    }
}