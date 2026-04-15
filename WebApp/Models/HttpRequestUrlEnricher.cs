using System;
using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

namespace WebApp.Models
{
    public class HttpRequestUrlEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory factory)
        {
            var httpContext = GetHttpContext();
            if (httpContext != null)
            {
                var url = httpContext.Request.Path.ToString();
                logEvent.AddPropertyIfAbsent(factory.CreateProperty("RequestUrl", url));
            }
        }

        private HttpContext GetHttpContext()
        {
            return ContextAccessor.HttpContext;
        }

        public IHttpContextAccessor ContextAccessor { get; }

        public HttpRequestUrlEnricher(IHttpContextAccessor contextAccessor)
        {
            ContextAccessor = contextAccessor;
        }
    }
}

using Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{
    public static void AddCustomEnrichers(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton<ILogEventEnricher, HttpRequestUrlEnricher>();
    }
}

using Xunit;
using Microsoft.AspNetCore.Http;
using Serilog.Events;
using Moq;

public class HttpRequestUrlEnricherTests
{
    [Fact]
    public void Enrich_ShouldAddRequestUrlToLogEvent()
    {
        var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
        var mockHttpContext = new DefaultHttpContext();
        mockHttpContext.Request.Path = "/test/path";
        mockHttpContextAccessor.Setup(_ => _.HttpContext).Returns(mockHttpContext);

        var enricher = new HttpRequestUrlEnricher(mockHttpContextAccessor.Object);
        var logEvent = new LogEvent(DateTimeOffset.Now, LogEventLevel.Information, null, new MessageTemplate("", new List<MessageTemplateToken>()), new List<LogEventProperty>());

        enricher.Enrich(logEvent, new LogEventPropertyFactory());

        Assert.True(logEvent.Properties.ContainsKey("RequestUrl"));
        Assert.Equal("/test/path", logEvent.Properties["RequestUrl"].ToString());
    }
}