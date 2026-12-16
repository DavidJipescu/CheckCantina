namespace CheckCantina.Web.Models.Entities;

public enum UserRole
{
    Student = 1,
    Admin = 2
}

/// <summary>
/// Reprezintă un utilizator al platformei CheckCantina (student sau administrator UPB).
/// </summary>
public class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Student;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
