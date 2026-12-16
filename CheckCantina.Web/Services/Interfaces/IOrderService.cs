using CheckCantina.Web.Models.DTOs;

namespace CheckCantina.Web.Services.Interfaces;

public interface IOrderService
{
    Task<IReadOnlyList<OrderDto>> GetUserOrdersAsync(int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<string>> PlaceOrderAsync(int userId, CreateOrderDto dto, CancellationToken cancellationToken = default);

    Task<ServiceResult> MarkAsPickedUpAsync(int orderId, CancellationToken cancellationToken = default);

    Task<ServiceResult> CancelOrderAsync(int orderId, int currentUserId, bool isAdmin, CancellationToken cancellationToken = default);
}
