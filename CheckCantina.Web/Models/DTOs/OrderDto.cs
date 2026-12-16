using System.ComponentModel.DataAnnotations;
using CheckCantina.Web.Models.Entities;

namespace CheckCantina.Web.Models.DTOs;

public class OrderItemDto
{
    public string MenuItemName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}

public class OrderDto
{
    public int Id { get; set; }

    public int CantinaId { get; set; }

    public string CantinaName { get; set; } = string.Empty;

    public string StudentName { get; set; } = string.Empty;

    public IReadOnlyList<OrderItemDto> Items { get; set; } = Array.Empty<OrderItemDto>();

    public decimal TotalPrice { get; set; }

    public string PickupCode { get; set; } = string.Empty;

    public OrderStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}

public class OrderItemRequestDto
{
    public int MenuItemId { get; set; }

    [Range(0, 5, ErrorMessage = "Poți selecta între 0 și 5 porții per preparat.")]
    public int Quantity { get; set; }
}

public class CreateOrderDto
{
    [Required]
    public int CantinaId { get; set; }

    public List<OrderItemRequestDto> Items { get; set; } = new();
}
