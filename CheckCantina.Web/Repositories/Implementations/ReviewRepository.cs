using CheckCantina.Web.Data;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CheckCantina.Web.Repositories.Implementations;

/// <summary>
/// Implementare EF Core a repository-ului pentru recenziile studenților.
/// </summary>
public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Review>> GetByCantinaIdAsync(int cantinaId, CancellationToken cancellationToken = default)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Where(r => r.CantinaId == cantinaId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<Review> AddAsync(Review review, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(review);

        await _context.Reviews.AddAsync(review, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return review;
    }
}
