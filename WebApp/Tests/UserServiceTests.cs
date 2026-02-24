namespace WebApp.Tests

using System.Threading.Tasks;
using Moq;
using Xunit;
using WebApp.Services;
using WebApp.Models;
using WebApp.Repositories;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _userService = new UserService(_userRepositoryMock.Object);
    }

    [Fact]
    public async Task UserExists_ShouldReturnTrue_WhenUserExists()
    {
        var userId = 1;
        _userRepositoryMock.Setup(repo => repo.UserExistsAsync(userId)).ReturnsAsync(true);

        var result = await _userService.UserExistsAsync(userId);

        Assert.True(result);
    }

    [Fact]
    public async Task UserExists_ShouldReturnFalse_WhenUserDoesNotExist()
    {
        var userId = 1;
        _userRepositoryMock.Setup(repo => repo.UserExistsAsync(userId)).ReturnsAsync(false);

        var result = await _userService.UserExistsAsync(userId);

        Assert.False(result);
    }

    [Fact]
    public async Task SaveUser_ShouldCallRepository_WhenUserIsValid()
    {
        var user = new User { Id = 1, Name = "Test User" };
        _userRepositoryMock.Setup(repo => repo.SaveUserAsync(user)).ReturnsAsync(true);

        var result = await _userService.SaveUserAsync(user);

        Assert.True(result);
        _userRepositoryMock.Verify(repo => repo.SaveUserAsync(user), Times.Once);
    }

    [Fact]
    public async Task SaveUser_ShouldReturnFalse_WhenUserIsInvalid()
    {
        var user = new User { Id = 0, Name = "" };

        var result = await _userService.SaveUserAsync(user);

        Assert.False(result);
    }

    [Fact]
    public async Task AssignRole_ShouldCallRepository_WhenRoleIsValid()
    {
        var userId = 1;
        var role = "Admin";
        _userRepositoryMock.Setup(repo => repo.AssignRoleAsync(userId, role)).ReturnsAsync(true);

        var result = await _userService.AssignRoleAsync(userId, role);

        Assert.True(result);
        _userRepositoryMock.Verify(repo => repo.AssignRoleAsync(userId, role), Times.Once);
    }

    [Fact]
    public async Task AssignRole_ShouldReturnFalse_WhenRoleIsInvalid()
    {
        var userId = 1;
        var role = "";

        var result = await _userService.AssignRoleAsync(userId, role);

        Assert.False(result);
    }
}