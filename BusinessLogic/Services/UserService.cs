using AutoMapper;
using BusinessLogic.Interfaces;
using BusinessLogic.Models;
using BusinessLogic.Validation;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BusinessLogic.Services;
public class UserService(IUnitOfWork uow, IMapper map) : IUserService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IMapper _mapper = map;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await _uow.UserRepository.GetFilteredAsync(f => true);
        return users is not null ? _mapper.Map<IEnumerable<UserDto>>(users) : throw new NotFoundException("Users");
    }

    public async Task<UserDto> GetByIdAsync(string id)
    {
        var user = await _uow.UserRepository.GetByIdAsync(Guid.Parse(id));
        return user is not null ? _mapper.Map<UserDto>(user) : throw new NotFoundException($"User with id: \"{id}\"");
    }

    public async Task UpdateAsync(UserWithPassword model)
    {
        var user = await _uow.UserRepository.GetByIdAsync(model.User.Id)
            ?? throw new NotFoundException($"User with id: \"{model.User.Id}\"");
        var newUser = _mapper.Map<User>(model.User);

        user.Username = newUser.Username;
        user.Password = _passwordHasher.HashPassword(user, model.Password);

        await _uow.UserRepository.UpdateAsync(user);
        await _uow.SaveAsync();
    }

    public async Task UpdateRoleAsync(UserRoleUpdateModel model)
    {
        var user = await _uow.UserRepository.GetByIdAsync(model.UserId)
            ?? throw new NotFoundException($"User with id: \"{model.UserId}\"");
        user.Role = model.NewRole;

        await _uow.UserRepository.UpdateAsync(user);
        await _uow.SaveAsync();
    }

    public async Task DeleteByIdAsync(string modelId)
    {
        _ = await _uow.UserRepository.GetByIdAsync(Guid.Parse(modelId)) ?? throw new NotFoundException($"User with id: \"{modelId}\"");
        await _uow.UserRepository.DeleteByIdAsync(Guid.Parse(modelId));
        await _uow.SaveAsync();
    }
}
