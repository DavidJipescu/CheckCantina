using CheckCantina.Web.Models.Entities;

namespace CheckCantina.Web.Repositories.Interfaces;

/// <summary>
/// Contract pentru operațiile de acces la date aferente cantinelor.
/// </summary>
public interface ICantinaRepository
{
    Task<IReadOnlyList<Cantina>> GetAllWithSummaryDataAsync(CancellationToken cancellationToken = default);

    Task<Cantina?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Cantina?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    Task<Cantina> AddAsync(Cantina cantina, CancellationToken cancellationToken = default);

    Task UpdateAsync(Cantina cantina, CancellationToken cancellationToken = default);

    Task DeleteAsync(Cantina cantina, CancellationToken cancellationToken = default);
}
