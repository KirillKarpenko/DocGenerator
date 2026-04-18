using BusinessLogic.Interfaces;
using BusinessLogic.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost, Route("Register")]
    public async Task<IActionResult> Register(RegisterModel request)
    {
        await _authService.Register(request);
        return Ok();
    }

    [HttpPost, Route("Login")]
    public async Task<IActionResult> Login(LoginModel request)
    {
        var token = await _authService.Login(request);
        return Ok(token);
    }
}
