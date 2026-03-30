using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginViewModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
            {
                return BadRequest(new { message = "Email and password are required." });
            }

            try
            {
                var user = await _userService.LoginAsync(model.Email, model.Password);
                if (user != null)
                {
                    return Ok(new { user, sessionInfo = "Session details here" });
                }
                return Unauthorized(new { message = "Invalid credentials." });
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet("signin")]
        public IActionResult SignIn()
        {
            var model = new UserLoginViewModel();
            return View(model);
        }

        [HttpPost("signin")]
        public async Task<IActionResult> SignIn(UserLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Simulating loading state
            var loading = true;

            var user = await _userService.AuthenticateAsync(model.Email, model.Password);
            if (user != null)
            {
                // Set user session and redirect
                return RedirectToAction("Index", "Home"); // Example
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        [HttpGet("signup")]
        public IActionResult GetSignUp()
        {
            return View();
        }

        [HttpPost("signup")]
        public async Task<IActionResult> PostSignUp(UserRegistrationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _userService.RegisterUserAsync(model);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            {
                return BadRequest(new { message = "Invalid email format." });
            }

            var displayName = email.Split('@')[0]; // Convert to PascalCase as needed
            string password = "p@55wOrd";

            var registrationModel = new UserRegistrationViewModel
            {
                DisplayName = displayName,
                Email = email,
                Password = password,
                ConfirmPassword = password,
                AutoLogin = true
            };

            // Simulating loading state
            var loading = true;

            try
            {
                await _userService.RegisterUserAsync(registrationModel);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
