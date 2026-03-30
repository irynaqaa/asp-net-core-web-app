using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class HelloApiController : Controller
    {
        public IActionResult Index()
        {
            var viewModel = new HelloApiViewModel
            {
                Name = "Vue",
                Result = ""
            };
            return View(viewModel);
        }
    }
}
