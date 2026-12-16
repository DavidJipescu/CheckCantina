using CheckCantina.Web.Extensions;
using CheckCantina.Web.Models.DTOs;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using CheckCantina.Web.Services.Interfaces;

namespace CheckCantina.Web.Services.Implementations;

public class CantinaService : ICantinaReadService, ICantinaWriteService
{
    private readonly ICantinaRepository _cantinaRepository;

    public CantinaService(ICantinaRepository cantinaRepository)
    {
        _cantinaRepository = cantinaRepository;
    }

    public async Task<IReadOnlyList<CantinaListItemDto>> GetAllCantinasAsync(
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var cantinas = await _cantinaRepository.GetAllWithSummaryDataAsync(cancellationToken);

        IEnumerable<Cantina> filtered = cantinas;
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string normalized = searchTerm.Trim();
            filtered = cantinas.Where(c =>
                c.Name.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
                c.Location.Contains(normalized, StringComparison.OrdinalIgnoreCase));
        }

        return filtered.Select(MapToListItemDto).ToList();
    }

    public async Task<CantinaDetailDto?> GetCantinaDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        var cantina = await _cantinaRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        return cantina is null ? null : MapToDetailDto(cantina);
    }

    public async Task<UpdateCantinaDto?> GetCantinaForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        var cantina = await _cantinaRepository.GetByIdAsync(id, cancellationToken);
        if (cantina is null)
        {
            return null;
        }

        return new UpdateCantinaDto
        {
            Id = cantina.Id,
            Name = cantina.Name,
            Location = cantina.Location,
            Schedule = cantina.Schedule
        };
    }

    public async Task<ServiceResult<int>> CreateCantinaAsync(
        CreateCantinaDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var now = DateTime.UtcNow;
        var entity = new Cantina
        {
            Name = dto.Name.Trim(),
            Location = dto.Location.Trim(),
            Schedule = dto.Schedule.Trim(),
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        var created = await _cantinaRepository.AddAsync(entity, cancellationToken);
        return ServiceResult<int>.Ok(created.Id);
    }

    public async Task<ServiceResult> UpdateCantinaAsync(
        UpdateCantinaDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var existing = await _cantinaRepository.GetByIdAsync(dto.Id, cancellationToken);
        if (existing is null)
        {
            return ServiceResult.Fail("Cantina selectată nu a fost găsită.");
        }

        existing.Name = dto.Name.Trim();
        existing.Location = dto.Location.Trim();
        existing.Schedule = dto.Schedule.Trim();
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _cantinaRepository.UpdateAsync(existing, cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteCantinaAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _cantinaRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return ServiceResult.Fail("Cantina selectată nu a fost găsită.");
        }

        await _cantinaRepository.DeleteAsync(existing, cancellationToken);
        return ServiceResult.Ok();
    }

    private static CantinaListItemDto MapToListItemDto(Cantina cantina)
    {
        return new CantinaListItemDto
        {
            Id = cantina.Id,
            Name = cantina.Name,
            Location = cantina.Location,
            Schedule = cantina.Schedule,
            AverageRating = cantina.CalculateAverageRating(),
            ReviewCount = cantina.Reviews.Count,
            AvailableMenuItemsCount = cantina.MenuItems.Count(m => m.IsAvailable && m.AvailablePortions > 0),
            TotalAvailablePortions = cantina.MenuItems.Where(m => m.IsAvailable).Sum(m => m.AvailablePortions)
        };
    }

    private static CantinaDetailDto MapToDetailDto(Cantina cantina)
    {
        var menuGroups = Enum.GetValues<MenuCategory>()
            .Select(category => new MenuCategoryGroupDto
            {
                Category = category,
                CategoryDisplayName = category.GetDisplayName(),
                IconClass = category.GetIconClass(),
                Items = cantina.MenuItems
                    .Where(m => m.Category == category)
                    .OrderByDescending(m => m.IsAvailable && m.AvailablePortions > 0)
                    .ThenBy(m => m.Name)
                    .Select(MapToMenuItemDto)
                    .ToList()
            })
            .ToList();

        var reviews = cantina.Reviews
            .OrderByDescending(r => r.CreatedAtUtc)
            .Select(MapToReviewDto)
            .ToList();

        return new CantinaDetailDto
        {
            Id = cantina.Id,
            Name = cantina.Name,
            Location = cantina.Location,
            Schedule = cantina.Schedule,
            AverageRating = cantina.CalculateAverageRating(),
            AverageFoodRating = cantina.CalculateAverageCategoryRating(r => r.FoodRating),
            AverageStaffRating = cantina.CalculateAverageCategoryRating(r => r.StaffRating),
            AverageExperienceRating = cantina.CalculateAverageCategoryRating(r => r.ExperienceRating),
            AverageHallRating = cantina.CalculateAverageCategoryRating(r => r.HallRating),
            ReviewCount = cantina.Reviews.Count,
            TotalAvailablePortions = cantina.MenuItems.Where(m => m.IsAvailable).Sum(m => m.AvailablePortions),
            UpdatedAtUtc = cantina.UpdatedAtUtc,
            MenuGroups = menuGroups,
            Reviews = reviews
        };
    }

    private static MenuItemDto MapToMenuItemDto(MenuItem item)
    {
        return new MenuItemDto
        {
            Id = item.Id,
            CantinaId = item.CantinaId,
            Name = item.Name,
            Category = item.Category,
            CategoryDisplayName = item.Category.GetDisplayName(),
            Price = item.Price,
            AvailablePortions = item.AvailablePortions,
            IsAvailable = item.IsAvailable
        };
    }

    private static ReviewDto MapToReviewDto(Review review)
    {
        return new ReviewDto
        {
            Id = review.Id,
            CantinaId = review.CantinaId,
            AuthorName = review.AuthorName,
            FoodRating = review.FoodRating,
            StaffRating = review.StaffRating,
            ExperienceRating = review.ExperienceRating,
            HallRating = review.HallRating,
            OverallRating = review.CalculateOverallRating(),
            Comment = review.Comment,
            CreatedAtUtc = review.CreatedAtUtc
        };
    }
}
