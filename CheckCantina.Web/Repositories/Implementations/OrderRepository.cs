using CheckCantina.Web.Data;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CheckCantina.Web.Repositories.Implementations;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PortionOrder>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.PortionOrders
            .AsNoTracking()
            .AsSplitQuery()
            .Include(o => o.Cantina)
            .Include(o => o.User)
            .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PortionOrder>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.PortionOrders
            .AsNoTracking()
            .AsSplitQuery()
            .Include(o => o.Cantina)
            .Include(o => o.User)
            .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<PortionOrder?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.PortionOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<int> GetUserDailyQuantityForItemAsync(
        int userId,
        int menuItemId,
        DateTime utcDate,
        CancellationToken cancellationToken = default)
    {
        var dayStart = DateTime.SpecifyKind(utcDate.Date, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);

        return await _context.PortionOrderItems
            .AsNoTracking()
            .Where(i =>
                i.MenuItemId == menuItemId &&
                i.PortionOrder != null &&
                i.PortionOrder.UserId == userId &&
                i.PortionOrder.Status != OrderStatus.Anulata &&
                i.PortionOrder.CreatedAtUtc >= dayStart &&
                i.PortionOrder.CreatedAtUtc < dayEnd)
            .SumAsync(i => (int?)i.Quantity, cancellationToken) ?? 0;
    }

    public async Task<PortionOrder> AddAsync(PortionOrder order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        await _context.PortionOrders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return order;
    }

    public async Task UpdateAsync(PortionOrder order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        _context.PortionOrders.Update(order);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
