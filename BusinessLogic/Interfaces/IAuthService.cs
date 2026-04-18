using BusinessLogic.Models;

namespace BusinessLogic.Interfaces;
public interface IAuthService
{
    Task<string> Login(LoginModel loginModel);

    Task Register(RegisterModel model);
}
