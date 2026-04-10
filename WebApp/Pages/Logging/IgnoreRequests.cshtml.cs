namespace WebApp.Pages.Logging
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using System.ComponentModel.DataAnnotations;
    using System.Threading.Tasks;

    public class IgnoreRequestsModel : PageModel
    {
        private readonly LoggingService _loggingService;

        public IgnoreRequestsModel(LoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        [BindProperty]
        [Required]
        public string Filter { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _loggingService.IgnoreRequestsMatching(Filter);
            return RedirectToPage("./Index");
        }
    }
}