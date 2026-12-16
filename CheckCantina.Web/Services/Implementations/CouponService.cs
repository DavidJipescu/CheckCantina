using CheckCantina.Web.Models.DTOs;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using CheckCantina.Web.Services.Interfaces;

namespace CheckCantina.Web.Services.Implementations;

public class CouponService(ICouponRepository couponRepository) : ICouponReadService, ICouponWriteService
{
    public async Task<IReadOnlyList<CouponDto>> GetActiveCouponsAsync(CancellationToken cancellationToken = default)
    {
        var coupons = await couponRepository.GetAllActiveAsync(cancellationToken);
        return coupons.Select(MapToDto).ToList();
    }

    public async Task<CouponDto?> GetCouponByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var coupon = await couponRepository.GetByIdAsync(id, cancellationToken);
        return coupon is null ? null : MapToDto(coupon);
    }

    public async Task<ServiceResult<int>> CreateCouponAsync(
        CreateCouponDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var expiresUtc = DateTime.SpecifyKind(dto.ExpiresAtUtc.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
        if (expiresUtc <= DateTime.UtcNow)
        {
            return ServiceResult<int>.Fail("Data expirării trebuie să fie în viitor.");
        }

        string uniqueCode = $"UPB-{DateTime.UtcNow:yyyy}-{Random.Shared.Next(1000, 9999)}";

        var entity = new Coupon
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            DiscountLabel = dto.DiscountLabel.Trim(),
            Code = uniqueCode,
            CantinaScope = dto.CantinaScope.Trim(),
            ExpiresAtUtc = expiresUtc,
            IsActive = true
        };

        var created = await couponRepository.AddAsync(entity, cancellationToken);
        return ServiceResult<int>.Ok(created.Id);
    }

    public async Task<ServiceResult> DeleteCouponAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await couponRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return ServiceResult.Fail("Cuponul selectat nu a fost găsit.");
        }

        await couponRepository.DeleteAsync(existing, cancellationToken);
        return ServiceResult.Ok();
    }

    private static CouponDto MapToDto(Coupon coupon)
    {
        return new CouponDto
        {
            Id = coupon.Id,
            Title = coupon.Title,
            Description = coupon.Description,
            DiscountLabel = coupon.DiscountLabel,
            Code = coupon.Code,
            CantinaScope = coupon.CantinaScope,
            ExpiresAtUtc = coupon.ExpiresAtUtc,
            IsActive = coupon.IsActive
        };
    }
}
