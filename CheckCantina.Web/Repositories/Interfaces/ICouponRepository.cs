using CheckCantina.Web.Models.Entities;

namespace CheckCantina.Web.Repositories.Interfaces;

public interface ICouponRepository
{
    Task<IReadOnlyList<Coupon>> GetAllActiveAsync(CancellationToken cancellationToken = default);

    Task<Coupon?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Coupon> AddAsync(Coupon coupon, CancellationToken cancellationToken = default);

    Task DeleteAsync(Coupon coupon, CancellationToken cancellationToken = default);
}
