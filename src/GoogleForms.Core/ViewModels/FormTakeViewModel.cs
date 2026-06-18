using GoogleForms.Core.DTOs;

namespace GoogleForms.Core.ViewModels;

public class FormTakeViewModel
{
    public int FormId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<QuestionDto> Questions { get; set; } = new();
    public string? ShareToken { get; set; }
    public bool IsArabic { get; set; } = false;
}
