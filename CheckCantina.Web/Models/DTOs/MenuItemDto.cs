using System.ComponentModel.DataAnnotations;
using CheckCantina.Web.Models.Entities;

namespace CheckCantina.Web.Models.DTOs;

public class MenuItemDto
{
    public int Id { get; set; }

    public int CantinaId { get; set; }

    public string Name { get; set; } = string.Empty;

    public MenuCategory Category { get; set; }

    public string CategoryDisplayName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int AvailablePortions { get; set; }

    public bool IsAvailable { get; set; }
}

public class MenuCategoryGroupDto
{
    public MenuCategory Category { get; set; }

    public string CategoryDisplayName { get; set; } = string.Empty;

    public string IconClass { get; set; } = string.Empty;

    public IReadOnlyList<MenuItemDto> Items { get; set; } = Array.Empty<MenuItemDto>();
}

public class CreateMenuItemDto
{
    [Required]
    public int CantinaId { get; set; }

    [Display(Name = "Denumire preparat")]
    [Required(ErrorMessage = "Denumirea preparatului este obligatorie.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Denumirea trebuie să aibă între 2 și 120 de caractere.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Categorie")]
    [Required(ErrorMessage = "Categoria este obligatorie.")]
    public MenuCategory Category { get; set; } = MenuCategory.FelPrincipal;

    [Display(Name = "Preț (RON)")]
    [Required(ErrorMessage = "Prețul este obligatoriu.")]
    [Range(0.5, 500.0, ErrorMessage = "Prețul trebuie să fie între 0.50 și 500.00 RON.")]
    public decimal Price { get; set; } = 12.00m;

    [Display(Name = "Număr porții disponibile")]
    [Required(ErrorMessage = "Numărul de porții este obligatoriu.")]
    [Range(0, 1000, ErrorMessage = "Numărul de porții trebuie să fie între 0 și 1000.")]
    public int AvailablePortions { get; set; } = 25;

    [Display(Name = "Disponibil în meniu")]
    public bool IsAvailable { get; set; } = true;
}

public class UpdateMenuItemDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    public int CantinaId { get; set; }

    [Display(Name = "Denumire preparat")]
    [Required(ErrorMessage = "Denumirea preparatului este obligatorie.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Denumirea trebuie să aibă între 2 și 120 de caractere.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Categorie")]
    [Required(ErrorMessage = "Categoria este obligatorie.")]
    public MenuCategory Category { get; set; }

    [Display(Name = "Preț (RON)")]
    [Required(ErrorMessage = "Prețul este obligatoriu.")]
    [Range(0.5, 500.0, ErrorMessage = "Prețul trebuie să fie între 0.50 și 500.00 RON.")]
    public decimal Price { get; set; }

    [Display(Name = "Număr porții disponibile")]
    [Required(ErrorMessage = "Numărul de porții este obligatoriu.")]
    [Range(0, 1000, ErrorMessage = "Numărul de porții trebuie să fie între 0 și 1000.")]
    public int AvailablePortions { get; set; }

    [Display(Name = "Disponibil în meniu")]
    public bool IsAvailable { get; set; }
}
