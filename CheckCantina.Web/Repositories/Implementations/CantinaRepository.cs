using CheckCantina.Web.Data;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CheckCantina.Web.Repositories.Implementations;

/// <summary>
/// Implementare EF Core a repository-ului pentru cantine.
/// </summary>
public class CantinaRepository : ICantinaRepository
{
    private readonly AppDbContext _context;

    public CantinaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Cantina>> GetAllWithSummaryDataAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Cantinas
            .AsNoTracking()
            .AsSplitQuery()
            .Include(c => c.MenuItems)
            .Include(c => c.Reviews)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Cantina?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Cantinas
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Cantina?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Cantinas
            .AsNoTracking()
            .AsSplitQuery()
            .Include(c => c.MenuItems)
            .Include(c => c.Reviews)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Cantinas
            .AsNoTracking()
            .AnyAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Cantina> AddAsync(Cantina cantina, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cantina);

        await _context.Cantinas.AddAsync(cantina, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return cantina;
    }

    public async Task UpdateAsync(Cantina cantina, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cantina);

        _context.Cantinas.Update(cantina);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Cantina cantina, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cantina);

        _context.Cantinas.Remove(cantina);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
