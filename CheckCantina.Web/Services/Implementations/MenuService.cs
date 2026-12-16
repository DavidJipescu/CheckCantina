using CheckCantina.Web.Models.DTOs;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using CheckCantina.Web.Services.Interfaces;

namespace CheckCantina.Web.Services.Implementations;

public class MenuService : IMenuService
{
    private readonly IMenuRepository _menuRepository;
    private readonly ICantinaRepository _cantinaRepository;

    public MenuService(IMenuRepository menuRepository, ICantinaRepository cantinaRepository)
    {
        _menuRepository = menuRepository;
        _cantinaRepository = cantinaRepository;
    }

    public async Task<ServiceResult<int>> AddMenuItemAsync(
        CreateMenuItemDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (!await _cantinaRepository.ExistsAsync(dto.CantinaId, cancellationToken))
        {
            return ServiceResult<int>.Fail("Cantina specificată nu există.");
        }

        var validationError = ValidateMenuItem(dto.Category, dto.Price, dto.AvailablePortions);
        if (validationError is not null)
        {
            return ServiceResult<int>.Fail(validationError);
        }

        var item = new MenuItem
        {
            CantinaId = dto.CantinaId,
            Name = dto.Name.Trim(),
            Category = dto.Category,
            Price = Math.Round(dto.Price, 2),
            AvailablePortions = dto.AvailablePortions,
            IsAvailable = dto.IsAvailable && dto.AvailablePortions > 0,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var created = await _menuRepository.AddAsync(item, cancellationToken);
        return ServiceResult<int>.Ok(created.Id);
    }

    public async Task<ServiceResult> UpdateMenuItemAsync(
        UpdateMenuItemDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var validationError = ValidateMenuItem(dto.Category, dto.Price, dto.AvailablePortions);
        if (validationError is not null)
        {
            return ServiceResult.Fail(validationError);
        }

        var existing = await _menuRepository.GetByIdAsync(dto.Id, cancellationToken);
        if (existing is null || existing.CantinaId != dto.CantinaId)
        {
            return ServiceResult.Fail("Preparatul selectat nu a fost găsit.");
        }

        existing.Name = dto.Name.Trim();
        existing.Category = dto.Category;
        existing.Price = Math.Round(dto.Price, 2);
        existing.AvailablePortions = dto.AvailablePortions;
        existing.IsAvailable = dto.IsAvailable && dto.AvailablePortions > 0;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _menuRepository.UpdateAsync(existing, cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<int>> ToggleAvailabilityAsync(
        int menuItemId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _menuRepository.GetByIdAsync(menuItemId, cancellationToken);
        if (existing is null)
        {
            return ServiceResult<int>.Fail("Preparatul selectat nu a fost găsit.");
        }

        existing.IsAvailable = !existing.IsAvailable;
        if (existing.IsAvailable && existing.AvailablePortions == 0)
        {
            existing.AvailablePortions = 10;
        }
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _menuRepository.UpdateAsync(existing, cancellationToken);
        return ServiceResult<int>.Ok(existing.CantinaId);
    }

    public async Task<ServiceResult<int>> DeleteMenuItemAsync(
        int menuItemId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _menuRepository.GetByIdAsync(menuItemId, cancellationToken);
        if (existing is null)
        {
            return ServiceResult<int>.Fail("Preparatul selectat nu a fost găsit.");
        }

        int cantinaId = existing.CantinaId;
        await _menuRepository.DeleteAsync(existing, cancellationToken);
        return ServiceResult<int>.Ok(cantinaId);
    }

    private static string? ValidateMenuItem(MenuCategory category, decimal price, int availablePortions)
    {
        if (!Enum.IsDefined(category))
        {
            return "Categoria selectată nu este validă.";
        }

        if (price <= 0m)
        {
            return "Prețul preparatului trebuie să fie mai mare decât 0 RON.";
        }

        if (availablePortions < 0)
        {
            return "Numărul de porții nu poate fi negativ.";
        }

        return null;
    }
}
