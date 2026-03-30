using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloWorldController : ControllerBase
    {
        /// <summary>
        /// Handles GET requests to greet a user.
        /// </summary>
        [HttpGet("hello")]
        public async Task<IActionResult> CanCallHelloService(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return BadRequest("Name cannot be null or empty.");
            }

            try
            {
                // Simulate processing time to ensure performance
                await Task.Delay(50); // Ensuring we can respond within 200 ms
                string greetingMessage = Hello(name);
                return Content(greetingMessage, "text/plain");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        /// <summary>
        /// Creates a greeting message for a given user name.
        /// </summary>
        /// <param name="userName">The user's name.</param>
        /// <returns>A greeting message.</returns>
        public string Hello(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                throw new ArgumentException("User name cannot be null or empty.");
            }

            return $"Hello, {userName}!";
        }

        /// <summary>
        /// Handles unmatched requests by returning the Index view.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            return View("~/Views/HelloWorld/Index.cshtml");
        }
    }
}
