namespace GoogleForms.Core.DTOs;

public class FormDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int UserId { get; set; }
    public string CreatedByUsername { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? ShareToken { get; set; }
    public int ResponseCount { get; set; }
    public List<QuestionDto> Questions { get; set; } = new();
}
