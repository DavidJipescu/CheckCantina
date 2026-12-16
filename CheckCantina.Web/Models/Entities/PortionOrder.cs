namespace CheckCantina.Web.Models.Entities;

public enum OrderStatus
{
    Activa = 1,
    Ridicata = 2,
    Anulata = 3
}

public class PortionOrder
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int CantinaId { get; set; }

    public decimal TotalPrice { get; set; }

    public string PickupCode { get; set; } = string.Empty;

    public OrderStatus Status { get; set; } = OrderStatus.Activa;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }

    public Cantina? Cantina { get; set; }

    public ICollection<PortionOrderItem> Items { get; set; } = new List<PortionOrderItem>();
}

public class PortionOrderItem
{
    public int Id { get; set; }

    public int PortionOrderId { get; set; }

    public int MenuItemId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public PortionOrder? PortionOrder { get; set; }

    public MenuItem? MenuItem { get; set; }
}
