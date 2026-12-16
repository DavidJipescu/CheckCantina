using CheckCantina.Web.Models.Entities;

namespace CheckCantina.Web.Repositories.Interfaces;

/// <summary>
/// Contract pentru operațiile de acces la date aferente recenziilor.
/// </summary>
public interface IReviewRepository
{
    Task<IReadOnlyList<Review>> GetByCantinaIdAsync(int cantinaId, CancellationToken cancellationToken = default);

    Task<Review> AddAsync(Review review, CancellationToken cancellationToken = default);
}
