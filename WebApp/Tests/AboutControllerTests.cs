using Xunit;
using WebApp.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Tests
{
    public class AboutControllerTests
    {
        [Fact]
        public void Index_ReturnsViewWithCorrectMessage()
        {
            // Arrange
            var controller = new AboutController();

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("This is the About page", result.ViewData["Message"]);
        }
    }
}
