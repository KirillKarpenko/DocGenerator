using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BusinessLogic.Interfaces;
using BusinessLogic.Models;
using BusinessLogic.Validation;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BusinessLogic.Services;
public class AuthService(IUnitOfWork uow, IOptions<JwtSettings> settings) : IAuthService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IOptions<JwtSettings> _settings = settings;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public async Task<string> Login(LoginModel loginModel)
    {
        var user = await _uow.UserRepository.GetByNameAsync(loginModel.Login);
        user = user is not null ? user : throw new ServiceException("Username or password is invalid");

        var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(user, user.Password, loginModel.Password);

        return passwordVerificationResult == PasswordVerificationResult.Success
            ? GenerateJwtToken(user)
            : throw new ServiceException("Username or password is invalid");
    }

    public async Task Register(RegisterModel model)
    {
        var user = new User()
        {
            Id = Guid.NewGuid(),
            Username = model.Username,
            Email = model.Email,
            Password = string.Empty,
            Role = Role.User,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        user.Password = _passwordHasher.HashPassword(user, model.Password);

        if (string.IsNullOrEmpty(user.Password))
        {
            throw new ServiceException("Password hashing failed");
        }

        await _uow.UserRepository.AddAsync(user);
        await _uow.SaveAsync();
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Value.Key!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: _settings.Value.Issuer,
            audience: _settings.Value.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.Value.ExpiresInMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
