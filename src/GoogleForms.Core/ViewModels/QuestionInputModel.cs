using GoogleForms.Core.Enums;

namespace GoogleForms.Core.ViewModels;

public class QuestionInputModel
{
    public int TempId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? QuestionTextAR { get; set; }
    public QuestionType QuestionType { get; set; } = QuestionType.Text;
    public DataClassification DataClassification { get; set; } = DataClassification.Public;
    public bool IsRequired { get; set; }
    public int Order { get; set; }
    public List<OptionInputModel> Options { get; set; } = new();
}

public class OptionInputModel
{
    public string OptionText { get; set; } = string.Empty;
    public string? OptionTextAR { get; set; }
    public int Order { get; set; }
}
