using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace YourNamespace.Controllers
{
    public class RoleController : Controller
    {
        /// <summary>
        /// Checks if the user has the required role before accessing certain routes.
        /// </summary>
        /// <param name="role">The role required for access.</param>
        /// <returns>A redirect to the appropriate page if access is denied; else the requested route.</returns>
        public async Task<IActionResult> RequiresRole(string role)
        {
            // Check if the user session exists
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                // Redirect to SignIn page with the current path as a query parameter
                return RedirectToAction("SignIn", new { returnUrl = HttpContext.Request.Path });
            }

            // Assuming a method GetUserRole() that retrieves the user's role
            var userRole = await GetUserRole();

            if (userRole == null)
            {
                // If there is no role, redirect to Forbidden page
                return RedirectToAction("Forbidden", new { role = role });
            }

            if (userRole != role)
            {
                // If the user does not have the required role, redirect
                return RedirectToAction("Forbidden", new { role = role });
            }

            // If the user has the required role, allow access to the requested route
            return View(); // or return appropriate IActionResult for successful access
        }

        private async Task<string> GetUserRole()
        {
            // Implement your logic to retrieve the user's role
            // For example: return await userService.GetUserRoleAsync();
            return "UserRole"; // Example return value, modify as needed
        }
    }
}
