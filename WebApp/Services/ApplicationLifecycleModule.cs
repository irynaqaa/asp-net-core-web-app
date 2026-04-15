using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public class ApplicationLifecycleModule
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApplicationLifecycleModule> _logger;

    public ApplicationLifecycleModule(RequestDelegate next, ILogger<ApplicationLifecycleModule> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        await OnBeginRequest(context);
        await _next(context);
        await OnEndRequest(context, stopwatch);
    }

    private Task OnBeginRequest(HttpContext context)
    {
        // Logic to handle the beginning of the request
        return Task.CompletedTask;
    }

    private Task OnEndRequest(HttpContext context, Stopwatch stopwatch)
    {
        stopwatch.Stop();
        OnLogRequest(context, stopwatch.ElapsedMilliseconds);
        return Task.CompletedTask;
    }

    private void OnLogRequest(HttpContext context, long duration)
    {
        var requestDetails = $"{context.Request.Method} {context.Request.Path} took {duration} ms";
        _logger.LogInformation(requestDetails);
    }
}