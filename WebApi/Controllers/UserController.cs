using System.Security.Claims;
using BusinessLogic.Interfaces;
using BusinessLogic.Models;
using DataAccess.Entities;
using Microsoft.AspNetCore.Mvc;
using WebApi.Attributes;

namespace WebApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet, Route("Profile")]
    public async Task<ActionResult<UserDto>> GetUserProfile()
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        string? userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return this.BadRequest("User not authorized");
        }

        var user = await _userService.GetByIdAsync(userId);

        return Ok(user);
    }

    [HttpGet]
    [RoleAuthorize(nameof(Role.Admin))]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var users = await this._userService.GetAllAsync();
        return this.Ok(users);
    }

    [HttpPut, Route("Role")]
    [RoleAuthorize(nameof(Role.Admin))]
    public async Task<IActionResult> UpdateUserRole(UserRoleUpdateModel model)
    {
        await _userService.UpdateRoleAsync(model);
        return NoContent();
    }
}
