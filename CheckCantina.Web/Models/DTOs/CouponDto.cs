using System.ComponentModel.DataAnnotations;

namespace CheckCantina.Web.Models.DTOs;

public class CouponDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string DiscountLabel { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string CantinaScope { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }

    public bool IsActive { get; set; }
}

public class CreateCouponDto
{
    [Display(Name = "Titlu ofertă")]
    [Required(ErrorMessage = "Titlul ofertei este obligatoriu.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Titlul trebuie să aibă între 3 și 120 de caractere.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Descriere")]
    [Required(ErrorMessage = "Descrierea este obligatorie.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Descrierea trebuie să aibă între 5 și 300 de caractere.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Reducere (ex: -20%, 1+1 Gratis)")]
    [Required(ErrorMessage = "Eticheta reducerii este obligatorie.")]
    [StringLength(40)]
    public string DiscountLabel { get; set; } = "-15%";

    [Display(Name = "Valabil la")]
    [Required(ErrorMessage = "Cantina / aria de valabilitate este obligatorie.")]
    [StringLength(100)]
    public string CantinaScope { get; set; } = "Toate cantinele UPB";

    [Display(Name = "Valabil până la")]
    [Required(ErrorMessage = "Data expirării este obligatorie.")]
    [DataType(DataType.Date)]
    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddDays(30).Date;
}
