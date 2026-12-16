using CheckCantina.Web.Models.DTOs;

namespace CheckCantina.Web.Services.Interfaces;

/// <summary>
/// Interfață de serviciu pentru gestionarea preparatelor din meniurile zilnice.
/// </summary>
public interface IMenuService
{
    Task<ServiceResult<int>> AddMenuItemAsync(CreateMenuItemDto dto, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateMenuItemAsync(UpdateMenuItemDto dto, CancellationToken cancellationToken = default);

    Task<ServiceResult<int>> ToggleAvailabilityAsync(int menuItemId, CancellationToken cancellationToken = default);

    Task<ServiceResult<int>> DeleteMenuItemAsync(int menuItemId, CancellationToken cancellationToken = default);
}
