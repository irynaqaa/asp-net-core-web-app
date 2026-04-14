using System;
using System.Linq.Expressions;
using Serilog;

namespace WebApp.Models
{
    public class LoggingConfiguration
    {
        public bool IsLoggingEnabled { get; set; } = true;
        public string StaticLogLevel { get; set; } = "Information";
        public Expression<Func<HttpContext, bool>> RequestFilterFunction { get; set; }

        public void EnableLogging()
        {
            IsLoggingEnabled = true;
        }

        public void DisableLogging()
        {
            IsLoggingEnabled = false;
        }

        public void SetStaticLogLevel(string logLevel)
        {
            StaticLogLevel = logLevel;
        }

        public void SetRequestFilter(Expression<Func<HttpContext, bool>> filter)
        {
            RequestFilterFunction = filter;
        }

        public void ResetRequestFilter()
        {
            RequestFilterFunction = null;
        }

        public void ResetConfiguration()
        {
            IsLoggingEnabled = true;
            StaticLogLevel = "Information";
            RequestFilterFunction = null;
        }

        public SerilogWebClassicConfiguration BuildConfiguration()
        {
            var config = new SerilogWebClassicConfiguration
            {
                IsLoggingEnabled = IsLoggingEnabled,
                StaticLogLevel = StaticLogLevel,
                RequestFilterFunction = RequestFilterFunction
            };
            return config;
        }
    }

    public class SerilogWebClassicConfiguration
    {
        public bool IsLoggingEnabled { get; set; }
        public string StaticLogLevel { get; set; }
        public Expression<Func<HttpContext, bool>> RequestFilterFunction { get; set; }
    }
}