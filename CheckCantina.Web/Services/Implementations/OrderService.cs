using CheckCantina.Web.Models.DTOs;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using CheckCantina.Web.Services.Interfaces;

namespace CheckCantina.Web.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMenuRepository _menuRepository;

    public OrderService(IOrderRepository orderRepository, IMenuRepository menuRepository)
    {
        _orderRepository = orderRepository;
        _menuRepository = menuRepository;
    }

    public async Task<IReadOnlyList<OrderDto>> GetUserOrdersAsync(int userId, CancellationToken cancellationToken = default)
    {
        var orders = await _orderRepository.GetByUserIdAsync(userId, cancellationToken);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _orderRepository.GetAllWithDetailsAsync(cancellationToken);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<ServiceResult<string>> PlaceOrderAsync(
        int userId,
        CreateOrderDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var requestedItems = dto.Items
            .Where(i => i.Quantity > 0)
            .GroupBy(i => i.MenuItemId)
            .Select(g => new OrderItemRequestDto
            {
                MenuItemId = g.Key,
                Quantity = g.Sum(x => x.Quantity)
            })
            .ToList();

        if (requestedItems.Count == 0)
        {
            return ServiceResult<string>.Fail("Selectează cel puțin un preparat (minim 1 porție) pentru a face o rezervare.");
        }

        if (requestedItems.Any(i => i.Quantity > 5))
        {
            return ServiceResult<string>.Fail("Poți rezerva maximum 5 porții din același preparat per comandă.");
        }

        var now = DateTime.UtcNow;
        var loadedItems = new List<(MenuItem Entity, int Quantity)>();

        foreach (var req in requestedItems)
        {
            var menuItem = await _menuRepository.GetByIdAsync(req.MenuItemId, cancellationToken);
            if (menuItem is null || menuItem.CantinaId != dto.CantinaId)
            {
                return ServiceResult<string>.Fail("Unul dintre preparatele selectate nu a fost găsit.");
            }

            if (!menuItem.IsAvailable || menuItem.AvailablePortions < req.Quantity)
            {
                return ServiceResult<string>.Fail(
                    $"Stoc insuficient pentru {menuItem.Name}. Porții disponibile: {menuItem.AvailablePortions}.");
            }

            int alreadyOrderedToday = await _orderRepository.GetUserDailyQuantityForItemAsync(
                userId, req.MenuItemId, now, cancellationToken);

            if (alreadyOrderedToday + req.Quantity > 5)
            {
                int remainingAllowed = Math.Max(0, 5 - alreadyOrderedToday);
                return ServiceResult<string>.Fail(
                    $"Limită zilnică depășită pentru {menuItem.Name}: ai comandat deja {alreadyOrderedToday} porții azi (maxim 5/zi, mai poți lua {remainingAllowed}).");
            }

            loadedItems.Add((menuItem, req.Quantity));
        }

        decimal totalPrice = 0m;
        var orderItems = new List<PortionOrderItem>();

        foreach (var (menuItem, quantity) in loadedItems)
        {
            menuItem.AvailablePortions -= quantity;
            if (menuItem.AvailablePortions == 0)
            {
                menuItem.IsAvailable = false;
            }
            menuItem.UpdatedAtUtc = now;

            await _menuRepository.UpdateAsync(menuItem, cancellationToken);

            totalPrice += menuItem.Price * quantity;
            orderItems.Add(new PortionOrderItem
            {
                MenuItemId = menuItem.Id,
                Quantity = quantity,
                UnitPrice = menuItem.Price
            });
        }

        string pickupCode = $"CC-{Random.Shared.Next(1000, 9999)}";
        var order = new PortionOrder
        {
            UserId = userId,
            CantinaId = dto.CantinaId,
            TotalPrice = Math.Round(totalPrice, 2),
            PickupCode = pickupCode,
            Status = OrderStatus.Activa,
            CreatedAtUtc = now,
            Items = orderItems
        };

        await _orderRepository.AddAsync(order, cancellationToken);
        return ServiceResult<string>.Ok(pickupCode);
    }

    public async Task<ServiceResult> MarkAsPickedUpAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            return ServiceResult.Fail("Rezervarea nu a fost găsită.");
        }

        if (order.Status != OrderStatus.Activa)
        {
            return ServiceResult.Fail("Doar rezervările active pot fi marcate ca ridicate.");
        }

        order.Status = OrderStatus.Ridicata;
        await _orderRepository.UpdateAsync(order, cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> CancelOrderAsync(
        int orderId,
        int currentUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            return ServiceResult.Fail("Rezervarea nu a fost găsită.");
        }

        if (!isAdmin && order.UserId != currentUserId)
        {
            return ServiceResult.Fail("Nu ai permisiunea de a anula această rezervare.");
        }

        if (order.Status != OrderStatus.Activa)
        {
            return ServiceResult.Fail("Doar rezervările active pot fi anulate.");
        }

        order.Status = OrderStatus.Anulata;
        await _orderRepository.UpdateAsync(order, cancellationToken);

        var now = DateTime.UtcNow;
        foreach (var item in order.Items)
        {
            var menuItem = await _menuRepository.GetByIdAsync(item.MenuItemId, cancellationToken);
            if (menuItem is not null)
            {
                menuItem.AvailablePortions += item.Quantity;
                menuItem.IsAvailable = true;
                menuItem.UpdatedAtUtc = now;
                await _menuRepository.UpdateAsync(menuItem, cancellationToken);
            }
        }

        return ServiceResult.Ok();
    }

    private static OrderDto MapToDto(PortionOrder order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CantinaId = order.CantinaId,
            CantinaName = order.Cantina?.Name ?? "-",
            StudentName = order.User?.FullName ?? "-",
            Items = order.Items.Select(i => new OrderItemDto
            {
                MenuItemName = i.MenuItem?.Name ?? "-",
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList(),
            TotalPrice = order.TotalPrice,
            PickupCode = order.PickupCode,
            Status = order.Status,
            CreatedAtUtc = order.CreatedAtUtc
        };
    }
}
