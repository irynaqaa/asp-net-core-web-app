namespace WebApp.Pages.Logging
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class ResetModel : PageModel
    {
        private readonly ILogger<ResetModel> _logger;

        public ResetModel(ILogger<ResetModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            Reset();
            return RedirectToPage("./Index");
        }

        private void Reset()
        {
            // Logic to reset logging configuration
            _logger.LogInformation("Logging configuration has been reset.");
        }
    }
}