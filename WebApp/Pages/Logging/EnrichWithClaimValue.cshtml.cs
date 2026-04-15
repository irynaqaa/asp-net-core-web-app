namespace WebApp.Pages.Logging
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using System.ComponentModel.DataAnnotations;

    public class EnrichWithClaimValueModel : PageModel
    {
        [BindProperty]
        [Required]
        public string ClaimType { get; set; }

        [BindProperty]
        [Required]
        public string ClaimValue { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            EnrichWithClaimValue(ClaimType, ClaimValue);
            TempData["SuccessMessage"] = "Logs enriched successfully.";
            return RedirectToPage("./Index");
        }

        private void EnrichWithClaimValue(string claimType, string claimValue)
        {
            // Implementation of the enrichment logic goes here
        }
    }
}