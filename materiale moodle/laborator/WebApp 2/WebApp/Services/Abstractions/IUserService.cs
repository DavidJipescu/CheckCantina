using WebApp.Database.Entities;
using WebApp.Models;

namespace WebApp.Services.Abstractions;

public interface IUserService
{
    public Task<List<UserRecord>> GetUsers();
    public Task AddUser(UserAddRecord user);
    public Task UpdateUser(UserUpdateRecord user);
    public Task DeleteUser(Guid id);
}