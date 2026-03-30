using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace YourNamespace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OneTimeTearDownController : ControllerBase
    {
        private readonly IHelloService _helloService;
        private readonly IMyServices _myServices;

        public OneTimeTearDownController(IHelloService helloService, IMyServices myServices)
        {
            _helloService = helloService;
            _myServices = myServices;
        }

        [HttpPost]
        [Route("OnTimeTearDown")]
        public async Task<IActionResult> OneTimeTearDown()
        {
            // Validate Hello service response
            var helloResponse = await _helloService.SayHello("World");
            if (helloResponse != "Hello, World!")
            {
                return BadRequest("Invalid response from Hello service.");
            }

            // Validate Any method response
            var anyResponse = await _myServices.Any();
            if (anyResponse != "Hello, World!")
            {
                return BadRequest("Invalid response from MyServices.");
            }

            // Clean up resources after tests
            CleanUpResources();

            return Ok("OneTimeTearDown completed successfully.");
        }

        private void CleanUpResources()
        {
            // Dispose of any resources allocated during tests here
            // Example: releasing database connections, files, etc.
        }
    }
}
