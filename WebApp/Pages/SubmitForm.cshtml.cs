namespace WebApp.Pages
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using System.Threading.Tasks;

    public class SubmitFormModel : PageModel
    {
        private readonly PasswordFilterService _passwordFilterService;

        public SubmitFormModel(PasswordFilterService passwordFilterService)
        {
            _passwordFilterService = passwordFilterService;
        }

        [BindProperty]
        public string FormData { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _passwordFilterService.FilterPasswords(FormData);
            // Additional processing or logging can be done here

            return RedirectToPage("Success");
        }
    }
}