using GoogleForms.Core.Enums;

namespace GoogleForms.Core.Models;

public class Question
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? QuestionTextAR { get; set; }
    public QuestionType QuestionType { get; set; } = QuestionType.Text;
    public DataClassification DataClassification { get; set; } = DataClassification.Public;
    public bool IsRequired { get; set; } = false;
    public int Order { get; set; } = 0;

    public Form Form { get; set; } = null!;
    public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
}
