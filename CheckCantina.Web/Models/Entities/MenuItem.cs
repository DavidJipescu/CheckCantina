using System.ComponentModel.DataAnnotations;

namespace CheckCantina.Web.Models.Entities;

/// <summary>
/// Categoriile standard ale preparatelor din meniul zilnic al unei cantine.
/// </summary>
public enum MenuCategory
{
    [Display(Name = "Supe / Ciorbe")]
    SupeCiorbe = 1,

    [Display(Name = "Fel principal")]
    FelPrincipal = 2,

    [Display(Name = "Garnituri")]
    Garnituri = 3,

    [Display(Name = "Desert")]
    Desert = 4
}

/// <summary>
/// Reprezintă un preparat din meniul zilnic al unei cantine.
/// </summary>
public class MenuItem
{
    public int Id { get; set; }

    public int CantinaId { get; set; }

    public string Name { get; set; } = string.Empty;

    public MenuCategory Category { get; set; }

    public decimal Price { get; set; }

    public int AvailablePortions { get; set; }

    public bool IsAvailable { get; set; } = true;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public Cantina? Cantina { get; set; }
}
