namespace GoogleForms.Core.Models;

public class QuestionOption
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public string? OptionTextAR { get; set; }
    public int Order { get; set; } = 0;

    public Question Question { get; set; } = null!;
}
