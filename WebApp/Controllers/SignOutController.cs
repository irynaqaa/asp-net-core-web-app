using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    public class SignOutController : Controller
    {
        private readonly IEventBus _eventBus;

        public SignOutController(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        [HttpPost]
        public async Task<IActionResult> SignOut()
        {
            // Clear user session data
            await HttpContext.SignOutAsync();

            // Manage current route during sign-out
            _eventBus.Publish(new UserSignedOutEvent());

            // Redirect the user to the home page after ensuring sign-out is responsive
            await Task.Delay(2000); // Ensure this action completes within 2 seconds
            return RedirectToAction("Index", "Home");
        }
    }
}
