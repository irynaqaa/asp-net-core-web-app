using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace WebApp.Services
{
    public class ErrorLoggingService
    {
        private readonly ILogger<ErrorLoggingService> _logger;

        public ErrorLoggingService(ILogger<ErrorLoggingService> logger)
        {
            _logger = logger;
        }

        public void AddSerilogWebError(HttpContext context)
        {
            if (context == null)
            {
                return;
            }
            AddSerilogWebErrorInternal(context);
        }

        private void AddSerilogWebErrorInternal(HttpContext context)
        {
            var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
            var request = context.Request;
            var user = context.User;

            var errorDetails = new
            {
                ExceptionType = exception?.GetType().ToString(),
                Message = exception?.Message,
                StackTrace = exception?.StackTrace,
                RequestUrl = request.Path,
                UserName = user.Identity?.Name,
                UserClaims = user.Claims.Select(c => new { c.Type, c.Value })
            };

            _logger.LogError("An error occurred: {@ErrorDetails}", errorDetails);
            context.Items["ErrorDetails"] = errorDetails;
        }
    }
}