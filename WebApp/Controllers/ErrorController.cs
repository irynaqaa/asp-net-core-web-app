using Microsoft.AspNetCore.Mvc;
using System;
using System.Diagnostics;

namespace WebApp.Controllers
{
    public class ErrorController : Controller
    {
        private const string GenericErrorMessage = "An unexpected error occurred. Please try again later.";

        private readonly IErrorLoggingService _errorLoggingService;

        public ErrorController(IErrorLoggingService errorLoggingService)
        {
            _errorLoggingService = errorLoggingService;
        }

        [Route("Error")]
        public IActionResult HandleError()
        {
            var exceptionDetails = HttpContext.Features.Get<IExceptionHandlerFeature>();
            if (exceptionDetails != null)
            {
                var exception = exceptionDetails.Error;
                var userContext = HttpContext.User.Identity.IsAuthenticated;
                // Log the error details.
                _errorLoggingService.LogError(exception.GetType().Name, exception.Message, exception.StackTrace, userContext);

                string errorMessage;
                if (Environment.IsDevelopment())
                {
                    errorMessage = exception.ToString();
                }
                else
                {
                    errorMessage = GenericErrorMessage;
                }

                return View("Error", errorMessage);
            }
            return RedirectToAction("GenericError");
        }

        [Route("GenericError")]
        public IActionResult GenericError()
        {
            return View("Error", GenericErrorMessage);
        }
    }
}
