namespace WebApp.Controllers
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using WebApp.Events;

    public class SignOutController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAuthenticationService _authenticationService;
        private readonly EventBus _eventBus;

        public SignOutController(IHttpContextAccessor httpContextAccessor, IAuthenticationService authenticationService, EventBus eventBus)
        {
            _httpContextAccessor = httpContextAccessor;
            _authenticationService = authenticationService;
            _eventBus = eventBus;
        }

        [HttpPost]
        public async Task<IActionResult> SignOut()
        {
            try
            {
                var currentRoute = _httpContextAccessor.HttpContext.Request.Path;
                await _authenticationService.SignOutAsync();
                NotifyServerOfLogout();
                _eventBus.Publish(new SignOutEvent());

                return RedirectToAction("Index", "Home");
            }
            catch
            {
                return StatusCode(500, "An error occurred while signing out.");
            }
        }

        private void NotifyServerOfLogout()
        {
            // Logic to notify the server of the logout event
        }
    }
}