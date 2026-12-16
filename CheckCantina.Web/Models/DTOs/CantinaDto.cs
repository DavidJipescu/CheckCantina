using System.ComponentModel.DataAnnotations;

namespace CheckCantina.Web.Models.DTOs;

public class CantinaListItemDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Schedule { get; set; } = string.Empty;

    public double AverageRating { get; set; }

    public int ReviewCount { get; set; }

    public int AvailableMenuItemsCount { get; set; }

    public int TotalAvailablePortions { get; set; }
}

public class CantinaDetailDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Schedule { get; set; } = string.Empty;

    public double AverageRating { get; set; }

    public double AverageFoodRating { get; set; }

    public double AverageStaffRating { get; set; }

    public double AverageExperienceRating { get; set; }

    public double AverageHallRating { get; set; }

    public int ReviewCount { get; set; }

    public int TotalAvailablePortions { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public IReadOnlyList<MenuCategoryGroupDto> MenuGroups { get; set; } = Array.Empty<MenuCategoryGroupDto>();

    public IReadOnlyList<ReviewDto> Reviews { get; set; } = Array.Empty<ReviewDto>();
}

public class CreateCantinaDto
{
    [Display(Name = "Numele cantinei")]
    [Required(ErrorMessage = "Numele cantinei este obligatoriu.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Numele trebuie să aibă între 2 și 120 de caractere.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Locație / Campus")]
    [Required(ErrorMessage = "Locația este obligatorie.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Locația trebuie să aibă între 3 și 200 de caractere.")]
    public string Location { get; set; } = string.Empty;

    [Display(Name = "Program de funcționare")]
    [Required(ErrorMessage = "Programul de funcționare este obligatoriu.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Programul trebuie să aibă între 3 și 100 de caractere.")]
    public string Schedule { get; set; } = "Luni - Vineri: 11:30 - 16:00";
}

public class UpdateCantinaDto
{
    [Required]
    public int Id { get; set; }

    [Display(Name = "Numele cantinei")]
    [Required(ErrorMessage = "Numele cantinei este obligatoriu.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Numele trebuie să aibă între 2 și 120 de caractere.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Locație / Campus")]
    [Required(ErrorMessage = "Locația este obligatorie.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Locația trebuie să aibă între 3 și 200 de caractere.")]
    public string Location { get; set; } = string.Empty;

    [Display(Name = "Program de funcționare")]
    [Required(ErrorMessage = "Programul de funcționare este obligatoriu.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Programul trebuie să aibă între 3 și 100 de caractere.")]
    public string Schedule { get; set; } = string.Empty;
}
