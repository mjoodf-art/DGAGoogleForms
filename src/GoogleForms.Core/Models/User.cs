using GoogleForms.Core.Enums;

namespace GoogleForms.Core.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }
    public UserType Type { get; set; } = UserType.Creator;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Form> Forms { get; set; } = new List<Form>();
}
