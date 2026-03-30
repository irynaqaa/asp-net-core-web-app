using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class DragController : Controller
    {
        // GET: Drag
        public IActionResult Index()
        {
            return View("DragView");
        }
    }
}
