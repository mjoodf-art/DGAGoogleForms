using GoogleForms.Core.Enums;

namespace GoogleForms.Core.DTOs;

public class QuestionDto
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? QuestionTextAR { get; set; }
    public QuestionType QuestionType { get; set; }
    public DataClassification DataClassification { get; set; }
    public bool IsRequired { get; set; }
    public int Order { get; set; }
    public List<OptionDto> Options { get; set; } = new();
}
