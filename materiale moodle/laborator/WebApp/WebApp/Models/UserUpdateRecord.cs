namespace WebApp.Models;

public class UserUpdateRecord
{
    public UserUpdateRecord()
    {
    }
    
    public UserUpdateRecord(UserRecord user)
    {
        Id = user.Id;
        Email = user.Email;
        FirstName = user.FirstName;
        LastName = user.LastName;
    }
    
    public Guid Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
}