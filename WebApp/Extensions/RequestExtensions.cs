using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Extensions
{
    public static class RequestExtensions
    {
        public static IActionResult GetPageResult(this HttpRequest request, string virtualPath, IWebHostEnvironment env)
        {
            if (virtualPath != "/")
            {
                return new NotFoundResult();
            }

            var resolvedPath = Path.Combine(env.WebRootPath, "index.html");
            return new PhysicalFileResult(resolvedPath, "text/html");
        }
    }
}