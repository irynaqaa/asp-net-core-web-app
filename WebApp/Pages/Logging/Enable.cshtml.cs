namespace WebApp.Pages.Logging
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class EnableModel : PageModel
    {
        private readonly ILogger<EnableModel> _logger;

        public EnableModel(ILogger<EnableModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        public bool IsEnabled { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPostEnableLogging()
        {
            try
            {
                // Logic to enable logging
                IsEnabled = true;
                // Initialize or refresh logging configurations
                _logger.LogInformation("Logging has been enabled.");
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while enabling logging.");
                ModelState.AddModelError(string.Empty, "An error occurred while enabling logging.");
                return Page();
            }
        }
    }
}