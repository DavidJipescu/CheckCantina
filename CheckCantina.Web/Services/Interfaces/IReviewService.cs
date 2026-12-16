using CheckCantina.Web.Models.DTOs;

namespace CheckCantina.Web.Services.Interfaces;

/// <summary>
/// Interfață de serviciu pentru gestionarea recenziilor studenților.
/// </summary>
public interface IReviewService
{
    Task<ServiceResult> AddReviewAsync(CreateReviewDto dto, CancellationToken cancellationToken = default);
}
