namespace WebApp.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;

    public class RedirectController : ControllerBase
    {
        private readonly IRedirectService _redirectService;
        private readonly ILogger<RedirectController> _logger;

        public RedirectController(IRedirectService redirectService, ILogger<RedirectController> logger)
        {
            _redirectService = redirectService;
            _logger = logger;
        }

        [HttpGet("redirect")]
        public IActionResult Redirect(string path)
        {
            try
            {
                var result = _redirectService.HandleRedirect(path);
                if (result.IsInternalRedirect)
                {
                    return Ok(result);
                }
                return Redirect(result.ExternalUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during redirection.");
                return StatusCode(500, "Internal server error");
            }
        }
    }

    public interface IRedirectService
    {
        RedirectResult HandleRedirect(string path);
    }

    public class RedirectResult
    {
        public bool IsInternalRedirect { get; set; }
        public string ExternalUrl { get; set; }
    }
}