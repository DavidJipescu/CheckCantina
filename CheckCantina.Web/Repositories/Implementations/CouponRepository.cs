using CheckCantina.Web.Data;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CheckCantina.Web.Repositories.Implementations;

public class CouponRepository : ICouponRepository
{
    private readonly AppDbContext _context;

    public CouponRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Coupon>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _context.Coupons
            .AsNoTracking()
            .Where(c => c.IsActive && c.ExpiresAtUtc >= now)
            .OrderBy(c => c.ExpiresAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<Coupon?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Coupons
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Coupon> AddAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(coupon);

        await _context.Coupons.AddAsync(coupon, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return coupon;
    }

    public async Task DeleteAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(coupon);

        _context.Coupons.Remove(coupon);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
