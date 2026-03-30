using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using WebApp.Commands;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitController : ControllerBase
    {
        private readonly ILogger<VisitController> _logger;

        public VisitController(ILogger<VisitController> logger)
        {
            _logger = logger;
        }

        [HttpPost("visit")]
        public async Task<IActionResult> Visit([FromBody] VisitRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Url))
            {
                return BadRequest("Invalid request");
            }

            try
            {
                var command = new CustomVisitCommand();
                await command.OverwriteVisit(request.Url, request.Options);
                _logger.LogInformation($"Visited {request.Url} successfully.");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during visit to {Url}", request.Url);
                return StatusCode(500, "Internal server error");
            }
        }
    }

    public class VisitRequest
    {
        public string Url { get; set; }
        public object Options { get; set; }
    }
}
