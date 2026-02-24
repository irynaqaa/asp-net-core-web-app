namespace WebApp.Controllers

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class HomeController : Controller
{
    [RoleAuthorization("RequiredRole")]
    public IActionResult Index()
    {
        return View();
    }
}