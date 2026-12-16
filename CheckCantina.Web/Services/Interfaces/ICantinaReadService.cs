using CheckCantina.Web.Models.DTOs;

namespace CheckCantina.Web.Services.Interfaces;

/// <summary>
/// Interfață segregată exclusiv pentru operațiile de citire a cantinelor (ISP).
/// </summary>
public interface ICantinaReadService
{
    Task<IReadOnlyList<CantinaListItemDto>> GetAllCantinasAsync(string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<CantinaDetailDto?> GetCantinaDetailsAsync(int id, CancellationToken cancellationToken = default);

    Task<UpdateCantinaDto?> GetCantinaForEditAsync(int id, CancellationToken cancellationToken = default);
}
