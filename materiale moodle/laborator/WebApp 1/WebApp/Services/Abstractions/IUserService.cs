using WebApp.Models;

namespace WebApp.Services.Abstractions;

public interface IUserService
{
    public List<UserRecord> GetUsers();
    public void AddUser(UserAddRecord user);
    public void UpdateUser(UserUpdateRecord user);
    public void DeleteUser(Guid id);
}