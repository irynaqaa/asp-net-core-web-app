using System;
using Microsoft.AspNetCore.Http;

namespace WebApp.Services
{
    public interface ILoggingService
    {
        void AddSerilogWebError(HttpContext httpContext);
        void LogInformation(string message);
        void LogError(string message, Exception exception);
    }
}