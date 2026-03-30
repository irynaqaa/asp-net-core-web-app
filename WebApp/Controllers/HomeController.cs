using Microsoft.AspNetCore.Mvc;
using System;
using YourAppName.ViewModels;

namespace YourAppName.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserSessionService UserSessionService;

        public HomeController(IUserSessionService userSessionService)
        {
            UserSessionService = userSessionService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                if (UserSessionService.IsUserAuthenticated() || User.Identity.IsAuthenticated)
                {
                    var userName = UserSessionService.GetAuthenticatedUserName() ?? User.Identity.Name;
                    var userSessionViewModel = new UserSessionViewModel { Name = userName };
                    ViewBag.UserName = userSessionViewModel;
                    return View(new HomeViewModel { Result = string.Empty });
                }
                return RedirectToAction("SignIn", "Account");
            }
            catch(Exception ex)
            {
                // Log the error (elided for brevity)
                return View("Error", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
            }
        }

        [HttpGet]
        public IActionResult ThrowExceptionForTesting()
        {
            throw new Exception("This is a test exception.");
        }

        public IActionResult SignOut()
        {
            // Implement sign-out logic here
            return RedirectToAction("Index");
        }

        // Implement userSession getter if needed
        public UserSessionViewModel UserSession => new UserSessionViewModel
        {
            Name = UserSessionService.GetAuthenticatedUserName() ?? User.Identity.Name
        };
    }
}
