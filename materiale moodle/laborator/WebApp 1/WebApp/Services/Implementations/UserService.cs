using WebApp.Database;
using WebApp.Database.Entities;
using WebApp.Models;
using WebApp.Services.Abstractions;

namespace WebApp.Services.Implementations;

public class UserService(WebAppDatabaseContext context) : IUserService
{
    public List<UserRecord> GetUsers()
    {
        return context.Set<User>().Select(user => new UserRecord()
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        }).ToList();
    }

    public void AddUser(UserAddRecord user)
    {
        var entry = new User()
        {
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        };

        context.Add(entry);
        context.SaveChanges();
    }

    public void UpdateUser(UserUpdateRecord user)
    {
        var entry = context.Set<User>().Where(e => e.Id == user.Id).FirstOrDefault();

        if (entry == null)
        {
            return;
        }

        entry.FirstName = user.FirstName;
        entry.LastName = user.LastName;
        entry.Email = user.Email;

        context.Update(entry);
        context.SaveChanges();
    }

    public void DeleteUser(Guid id)
    {
        var entry = context.Set<User>().Where(e => e.Id == id).FirstOrDefault();

        if (entry == null)
        {
            return;
        }

        context.Remove(entry);
        context.SaveChanges();
    }
}