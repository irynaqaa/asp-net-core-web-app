namespace WebApp.Services

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

public class RedirectService
{
    private readonly ILogger<RedirectService> _logger;
    private readonly IActionContextAccessor _actionContextAccessor;
    private readonly HashSet<string> _allowedDomains;

    public RedirectService(ILogger<RedirectService> logger, IActionContextAccessor actionContextAccessor)
    {
        _logger = logger;
        _actionContextAccessor = actionContextAccessor;
        _allowedDomains = new HashSet<string> { "example.com", "anotherexample.com" };
    }

    public void Redirect(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            _logger.LogError("Redirect path is null or empty.");
            return;
        }

        if (Uri.TryCreate(path, UriKind.Absolute, out Uri uriResult) && uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps)
        {
            if (_allowedDomains.Contains(uriResult.Host))
            {
                _logger.LogInformation($"Redirecting to external URL: {path}");
                HttpContext.Current.Response.Redirect(path);
            }
            else
            {
                _logger.LogWarning($"Attempted to redirect to untrusted external URL: {path}");
            }
        }
        else
        {
            _logger.LogInformation($"Redirecting to internal route: {path}");
            var controller = _actionContextAccessor.ActionContext.RouteData.Values["controller"].ToString();
            var action = _actionContextAccessor.ActionContext.RouteData.Values["action"].ToString();
            var result = new RedirectToActionResult(action, controller, null);
            _actionContextAccessor.ActionContext.Result = result;
        }
    }
}