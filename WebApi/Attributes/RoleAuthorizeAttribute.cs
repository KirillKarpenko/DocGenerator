using System.Security.Claims;
using BusinessLogic.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApi.Attributes;

public class RoleAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    private readonly string[] _roles;

    public RoleAuthorizeAttribute(params string[] roles)
    {
        _roles = roles;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        if (user is null || user.Identity is null || !user.Identity.IsAuthenticated)
        {
            context.Result = new ObjectResult(new UnauthorizedException());
            return;
        }

        var role = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
        if (HasNoRequiredRole(role))
        {
            context.Result = new ObjectResult(new UnauthorizedException());
            return;
        }
    }

    private bool HasNoRequiredRole(string? role)
    {
        return string.IsNullOrWhiteSpace(role) || !_roles.Any(r =>
                r.Equals(role, StringComparison.OrdinalIgnoreCase));
    }
}
