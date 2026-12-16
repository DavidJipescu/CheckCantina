namespace CheckCantina.Web.Models.Entities;

/// <summary>
/// Reprezintă o ofertă / cupon promoțional pentru studenții UPB.
/// </summary>
public class Coupon
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string DiscountLabel { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string CantinaScope { get; set; } = "Toate cantinele UPB";

    public DateTime ExpiresAtUtc { get; set; }

    public bool IsActive { get; set; } = true;
}
