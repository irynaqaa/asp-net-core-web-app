using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    [Authorize]
    public class AuthController : Controller
    {
        public IActionResult CheckAuth()
        {
            if (User.Identity.IsAuthenticated)
            {
                var sessionData = new
                {
                    UserName = User.Identity.Name,
                    Roles = User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value)
                };
                return Json(sessionData);
            }
            return Json(new { isAuthenticated = false });
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignIn(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.ValidateUser(model.UserName, model.Password);

            if (result.IsSuccess)
            {
                if (model.RememberMe)
                {
                    // Set authentication cookie
                }
                // Emit 'signin' event
                return RedirectToAction("Home", "Index");
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        public IActionResult SignOut()
        {
            // Clear user session
            return RedirectToAction("Index", "Home");
        }

        public IActionResult RedirectToSignIn(string returnUrl)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("SignIn", new { returnUrl });
            }
            return null;
        }

        public IActionResult RedirectToForbidden(string requiredRole)
        {
            if (!User.IsInRole(requiredRole))
            {
                return RedirectToAction("Forbidden", new { role = requiredRole });
            }
            return null;
        }

        public IActionResult Redirect(string path)
        {
            if (Uri.IsWellFormedUriString(path, UriKind.Absolute))
            {
                return Redirect(path);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
