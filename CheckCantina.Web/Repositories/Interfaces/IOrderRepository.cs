using CheckCantina.Web.Models.Entities;

namespace CheckCantina.Web.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<IReadOnlyList<PortionOrder>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PortionOrder>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);

    Task<PortionOrder?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> GetUserDailyQuantityForItemAsync(int userId, int menuItemId, DateTime utcDate, CancellationToken cancellationToken = default);

    Task<PortionOrder> AddAsync(PortionOrder order, CancellationToken cancellationToken = default);

    Task UpdateAsync(PortionOrder order, CancellationToken cancellationToken = default);
}
