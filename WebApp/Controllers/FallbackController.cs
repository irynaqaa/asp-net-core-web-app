using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace WebApp.Controllers
{
    [Route("MyServices")]
    public class FallbackController : Controller
    {
        private const string FallbackRoute = "MyServices";
        private readonly string greetingMessage;

        public FallbackController()
        {
            greetingMessage = "Hello, {0}!";
        }

        [HttpGet]
        public IActionResult Any()
        {
            var requestPath = HttpContext.Request.Path;

            // Check for predefined routes
            if (requestPath.StartsWith("/greet"))
            {
                // Extract user name from the query string
                var userName = HttpContext.Request.Query["name"];  
                // Return personalized greeting
                var message = string.Format(greetingMessage, userName);
                return Json(new { message });
            }

            // If no match, return the index.html file
            return File("~/index.html", "text/html");
        }
    }
}
