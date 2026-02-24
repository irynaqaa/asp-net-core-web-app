namespace WebApp.Controllers

using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

public class CheckAuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IEventBus _eventBus;

    public CheckAuthController(IAuthService authService, IEventBus eventBus)
    {
        _authService = authService;
        _eventBus = eventBus;
    }

    [HttpPost("checkAuth")]
    public async Task<IActionResult> CheckAuth([FromBody] AuthenticateRequest request)
    {
        try
        {
            var result = await _authService.AuthenticateAsync(request);
            if (result.IsSuccess)
            {
                _eventBus.EmitSignInEvent(result.User);
                return Ok(result);
            }
            else
            {
                _eventBus.EmitSignOutEvent();
                return Unauthorized(result);
            }
        }
        catch
        {
            return StatusCode(500);
        }
    }
}