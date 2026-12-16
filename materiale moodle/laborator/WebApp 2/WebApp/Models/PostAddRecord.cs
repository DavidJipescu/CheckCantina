namespace WebApp.Models;

public class PostAddRecord
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public Guid UserId { get; set; }
}