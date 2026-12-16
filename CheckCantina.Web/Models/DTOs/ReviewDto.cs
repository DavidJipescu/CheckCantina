using System.ComponentModel.DataAnnotations;

namespace CheckCantina.Web.Models.DTOs;

public class ReviewDto
{
    public int Id { get; set; }

    public int CantinaId { get; set; }

    public string AuthorName { get; set; } = string.Empty;

    public int FoodRating { get; set; }

    public int StaffRating { get; set; }

    public int ExperienceRating { get; set; }

    public int HallRating { get; set; }

    public double OverallRating { get; set; }

    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}

public class CreateReviewDto
{
    [Required]
    public int CantinaId { get; set; }

    [Display(Name = "Nume student")]
    [Required(ErrorMessage = "Numele autorului este obligatoriu.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Numele trebuie să aibă între 2 și 80 de caractere.")]
    public string AuthorName { get; set; } = string.Empty;

    [Display(Name = "Mâncare (1–5)")]
    [Required]
    [Range(1, 5, ErrorMessage = "Nota pentru mâncare trebuie să fie între 1 și 5.")]
    public int FoodRating { get; set; } = 5;

    [Display(Name = "Personal (1–5)")]
    [Required]
    [Range(1, 5, ErrorMessage = "Nota pentru personal trebuie să fie între 1 și 5.")]
    public int StaffRating { get; set; } = 5;

    [Display(Name = "Experiență (1–5)")]
    [Required]
    [Range(1, 5, ErrorMessage = "Nota pentru experiență trebuie să fie între 1 și 5.")]
    public int ExperienceRating { get; set; } = 5;

    [Display(Name = "Salon (1–5)")]
    [Required]
    [Range(1, 5, ErrorMessage = "Nota pentru salon trebuie să fie între 1 și 5.")]
    public int HallRating { get; set; } = 5;

    [Display(Name = "Comentariu")]
    [Required(ErrorMessage = "Comentariul este obligatoriu.")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Comentariul trebuie să aibă între 3 și 500 de caractere.")]
    public string Comment { get; set; } = string.Empty;
}
