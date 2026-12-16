using CheckCantina.Web.Data;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CheckCantina.Web.Repositories.Implementations;

/// <summary>
/// Implementare EF Core a repository-ului pentru preparatele din meniu.
/// </summary>
public class MenuRepository : IMenuRepository
{
    private readonly AppDbContext _context;

    public MenuRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<MenuItem>> GetByCantinaIdAsync(int cantinaId, CancellationToken cancellationToken = default)
    {
        return await _context.MenuItems
            .AsNoTracking()
            .Where(m => m.CantinaId == cantinaId)
            .OrderBy(m => m.Category)
            .ThenBy(m => m.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<MenuItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.MenuItems
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<MenuItem> AddAsync(MenuItem menuItem, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(menuItem);

        await _context.MenuItems.AddAsync(menuItem, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return menuItem;
    }

    public async Task UpdateAsync(MenuItem menuItem, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(menuItem);

        _context.MenuItems.Update(menuItem);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(MenuItem menuItem, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(menuItem);

        _context.MenuItems.Remove(menuItem);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
