using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using YourProjectNamespace.Services; // Adjust this to your actual service namespace

namespace YourProjectNamespace.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService userService;

        public AccountController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpPost]
        [Route("/signin")]
        public IActionResult SignIn(string username, string password)
        {
            // Validate the credentials
            var user = userService.ValidateUser(username, password);
            if (user != null)
            {
                // Create user session
                HttpContext.Session.SetString("UserSession", user.Id.ToString());
                // Redirect to originally requested page or home
                string returnUrl = HttpContext.Request.Query["ReturnUrl"];
                return Redirect(!string.IsNullOrEmpty(returnUrl) ? returnUrl : "/home");
            }
            // If authentication fails, return to SignIn view with error message
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(); // Ensure you have a SignIn.cshtml view to return
        }

        [HttpPost]
        [Route("/signout")]
        public IActionResult SignOut()
        {
            // Clear the user session
            HttpContext.Session.Remove("UserSession");
            // Redirect to home page
            return RedirectToAction("Index", "Home");
        }
    }
}
