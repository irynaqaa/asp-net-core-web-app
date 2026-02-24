namespace WebApp.Controllers

using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using YourNamespace.Services;
using YourNamespace.Models;

[ApiController]
[Route("api/auth")]
public class CreateUserController : ControllerBase
{
    private readonly IUserService _userService;

    public CreateUserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("createuser")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || 
            string.IsNullOrWhiteSpace(request.Password) || 
            string.IsNullOrWhiteSpace(request.Email) || 
            string.IsNullOrWhiteSpace(request.Role))
        {
            return BadRequest("All fields are required.");
        }

        if (await _userService.UserExists(request.Username))
        {
            return Conflict("Username already exists.");
        }

        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = new AppUser
        {
            Username = request.Username,
            PasswordHash = hashedPassword,
            Email = request.Email
        };

        await _userService.SaveUser(user);
        await _userService.AssignRole(user, request.Role);

        return CreatedAtAction(nameof(CreateUser), new { id = user.Id }, user);
    }
}