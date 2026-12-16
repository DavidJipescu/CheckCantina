namespace CheckCantina.Web.Models.Entities;

/// <summary>
/// Reprezintă o recenzie cu 4 categorii de rating (1–5 stele) acordată unei cantine.
/// </summary>
public class Review
{
    public int Id { get; set; }

    public int CantinaId { get; set; }

    public string AuthorName { get; set; } = string.Empty;

    public int FoodRating { get; set; }

    public int StaffRating { get; set; }

    public int ExperienceRating { get; set; }

    public int HallRating { get; set; }

    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Cantina? Cantina { get; set; }
}
