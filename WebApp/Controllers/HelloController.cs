using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelloController : ControllerBase
    {
        private readonly ILogger<HelloController> _logger;

        public HelloController(ILogger<HelloController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<HelloResponse> GetGreeting([FromQuery] HelloRequest request)
        {
            string errorMessage;
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                errorMessage = "Name is required.";
                _logger.LogWarning(errorMessage);
                return BadRequest(new HelloResponse { Result = errorMessage });
            }

            string greetingMessage = $"Hello, {request.Name}!";
            _logger.LogInformation($"Greeting sent: {greetingMessage}");
            return Ok(new HelloResponse { Result = greetingMessage });
        }

        [HttpPost]
        public ActionResult<HelloResponse> GreetUser([FromBody] HelloViewModel model)
        {
            string errorMessage;
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                errorMessage = "Name is required.";
                _logger.LogWarning(errorMessage);
                return BadRequest(new HelloResponse { Result = errorMessage });
            }

            string greetingMessage = $"Hello, {model.Name}!";
            _logger.LogInformation($"Greeting sent: {greetingMessage}");
            return Ok(new { Result = greetingMessage });
        }
    }
}

public class HelloRequest
{
    public string Name { get; set; }
}

public class HelloResponse
{
    public string Result { get; set; }
}

public class HelloViewModel
{
    public string Name { get; set; }
}
