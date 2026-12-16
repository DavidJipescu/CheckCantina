using CheckCantina.Web.Models.DTOs;

namespace CheckCantina.Web.Services.Interfaces;

public interface ICouponReadService
{
    Task<IReadOnlyList<CouponDto>> GetActiveCouponsAsync(CancellationToken cancellationToken = default);

    Task<CouponDto?> GetCouponByIdAsync(int id, CancellationToken cancellationToken = default);
}

public interface ICouponWriteService
{
    Task<ServiceResult<int>> CreateCouponAsync(CreateCouponDto dto, CancellationToken cancellationToken = default);

    Task<ServiceResult> DeleteCouponAsync(int id, CancellationToken cancellationToken = default);
}
