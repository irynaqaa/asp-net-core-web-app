namespace WebApp.Pages.ClaimValue
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;
    using System.ComponentModel.DataAnnotations;
    using System.Threading.Tasks;

    public class ClaimValueModel : PageModel
    {
        private readonly ILogger<ClaimValueModel> _logger;

        public ClaimValueModel(ILogger<ClaimValueModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        [Required(ErrorMessage = "Claim Type is required.")]
        public string ClaimType { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Claim Value is required.")]
        public string ClaimValue { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _logger.LogClaimValue(ClaimType, ClaimValue);
            return RedirectToPage("./Success");
        }
    }
}