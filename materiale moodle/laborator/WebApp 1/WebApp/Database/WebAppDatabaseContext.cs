using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Database;

public class WebAppDatabaseContext(DbContextOptions<WebAppDatabaseContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}