using Microsoft.EntityFrameworkCore;
using WebApp.Database;
using WebApp.Database.Entities;
using WebApp.Models;
using WebApp.Services.Abstractions;

namespace WebApp.Services.Implementations;

public class UserService(WebAppDatabaseContext context) : IUserService
{
    public async Task<List<UserRecord>> GetUsers()
    {
        return await context.Set<User>().Select(user => new UserRecord
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        }).ToListAsync();
    }

    public async Task AddUser(UserAddRecord user)
    {
        var entry = new User
        {
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        };

        await context.AddAsync(entry);
        await context.SaveChangesAsync();
    }

    public async Task UpdateUser(UserUpdateRecord user)
    {
        var entry = await context.Set<User>().Where(e => e.Id == user.Id).FirstOrDefaultAsync();

        if (entry == null)
        {
            return;
        }

        entry.FirstName = user.FirstName;
        entry.LastName = user.LastName;
        entry.Email = user.Email;

        context.Update(entry);
        await context.SaveChangesAsync();
    }

    public async Task DeleteUser(Guid id)
    {
        var entry = await context.Set<User>().Where(e => e.Id == id).FirstOrDefaultAsync();

        if (entry == null)
        {
            return;
        }

        context.Remove(entry);
        await context.SaveChangesAsync();
    }
}