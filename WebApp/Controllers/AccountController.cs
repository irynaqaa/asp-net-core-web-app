using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using YourNamespace.Models; // Adjust according to your actual namespace.

namespace YourNamespace.Controllers
{
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;

        public AccountController(ILogger<AccountController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> SignOut()
        {
            try
            {
                await HttpContext.SignOutAsync();
                HttpContext.Session.Clear(); // Optional: Clear additional session data.
                return RedirectToAction("Index", "Home"); // Redirect to home or specific page.
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during sign out.");
                return View("Error", new ErrorViewModel { Message = "An error occurred during sign out." });
            }
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View(); // Display the sign-in form.
        }

        [HttpPost]
        public async Task<IActionResult> SignIn(SignInViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); // Return view with validation errors.
            }

            var existingSession = HttpContext.Session.GetString("UserSession"); // Check existing session.
            if (existingSession != null)
            {
                return RedirectToAction("Index", "Home"); // Redirect to home if session exists.
            }

            // Authenticate user logic here.
            bool isAuthenticated = AuthenticateUser(model.UserName, model.Password); // Replace with actual authentication.

            if (isAuthenticated)
            {
                HttpContext.Session.SetString("UserSession", model.Username); // Set session if authenticated.
                return RedirectToAction("Index", "Home"); // Redirect on success.
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model); // Return view with error message.
            }
        }

        private bool AuthenticateUser(string username, string password)
        {
            // Implement authentication logic.
            return username == "admin" && password == "password"; // Dummy check.
        }
    }
}
