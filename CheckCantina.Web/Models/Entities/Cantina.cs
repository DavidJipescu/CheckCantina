namespace CheckCantina.Web.Models.Entities;

/// <summary>
/// Reprezintă o cantină studențească din campusul universitar UPB.
/// </summary>
public class Cantina
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Schedule { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
