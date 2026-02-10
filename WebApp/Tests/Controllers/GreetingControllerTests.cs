using System;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using WebApp.Controllers;
using WebApp.Models;

namespace WebApp.Tests.Controllers
{
    public class GreetingControllerTests
    {
        private GreetingController CreateController(out Mock<IGreetingService> mockService)
        {
            mockService = new Mock<IGreetingService>();
            mockService.Setup(s => s.Greet(It.IsAny<GreetingRequest>()))
                .Returns((GreetingRequest req) => new GreetingResponse { Result = $"Hello, {req.Name}!" });
            return new GreetingController(mockService.Object);
        }

        [Fact]
        public void Any_ReturnsGreeting_ForNameAlice()
        {
            var controller = CreateController(out var mock);
            var request = new GreetingRequest { Name = "Alice" };
            var result = controller.Any(request) as OkObjectResult;
            Assert.NotNull(result);
            var response = result.Value as GreetingResponse;
            Assert.Equal("Hello, Alice!", response?.Result);
            Assert.Equal(200, result.StatusCode);
        }

        [Fact]
        public void Any_ReturnsGreeting_ForEmptyName()
        {
            var controller = CreateController(out var mock);
            var request = new GreetingRequest { Name = "" };
            var result = controller.Any(request) as OkObjectResult;
            var response = result.Value as GreetingResponse;
            Assert.Equal("Hello, !", response?.Result);
        }

        [Fact]
        public void Any_ReturnsGreeting_ForNullName()
        {
            var controller = CreateController(out var mock);
            var request = new GreetingRequest { Name = null };
            var result = controller.Any(request) as OkObjectResult;
            var response = result.Value as GreetingResponse;
            Assert.Equal("Hello, !", response?.Result);
        }
    }
}