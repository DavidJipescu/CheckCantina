using CheckCantina.Web.Models.Entities;

namespace CheckCantina.Web.Repositories.Interfaces;

/// <summary>
/// Contract pentru operațiile de acces la date aferente preparatelor din meniu.
/// </summary>
public interface IMenuRepository
{
    Task<IReadOnlyList<MenuItem>> GetByCantinaIdAsync(int cantinaId, CancellationToken cancellationToken = default);

    Task<MenuItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<MenuItem> AddAsync(MenuItem menuItem, CancellationToken cancellationToken = default);

    Task UpdateAsync(MenuItem menuItem, CancellationToken cancellationToken = default);

    Task DeleteAsync(MenuItem menuItem, CancellationToken cancellationToken = default);
}
