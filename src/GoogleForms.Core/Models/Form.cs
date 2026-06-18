namespace GoogleForms.Core.Models;

public class Form
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public int UserId { get; set; }
    public bool IsActive { get; set; } = true;
    public string? ShareToken { get; set; }    // GUID token for public sharing link

    public User User { get; set; } = null!;
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<FormResponse> Responses { get; set; } = new List<FormResponse>();
}
