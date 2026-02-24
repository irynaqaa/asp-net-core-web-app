namespace WebApp.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.IO;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class FallbackForClientRoutesController : ControllerBase
    {
        private readonly ILogger<FallbackForClientRoutesController> _logger;

        public FallbackForClientRoutesController(ILogger<FallbackForClientRoutesController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Any([FromQuery] FallbackForClientRoutes fallback)
        {
            _logger.LogInformation("Incoming request path: {PathInfo}", HttpContext.Request.Path);
            var result = await GetPageResult();
            return Content(result, "text/html");
        }

        private async Task<string> GetPageResult()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "index.html");
            return await System.IO.File.ReadAllTextAsync(filePath);
        }
    }

    public class FallbackForClientRoutes
    {
        // Define properties as needed
    }
}