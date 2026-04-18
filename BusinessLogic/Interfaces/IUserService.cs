using BusinessLogic.Models;

namespace BusinessLogic.Interfaces;
public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllAsync();

    Task<UserDto> GetByIdAsync(string id);

    Task UpdateAsync(UserWithPassword model);

    Task UpdateRoleAsync(UserRoleUpdateModel model);

    Task DeleteByIdAsync(string modelId);
}
