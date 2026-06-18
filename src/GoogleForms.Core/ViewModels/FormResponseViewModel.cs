using GoogleForms.Core.DTOs;

namespace GoogleForms.Core.ViewModels;

public class FormResponseViewModel
{
    public FormDto Form { get; set; } = null!;
    public int TotalResponses { get; set; }
    public List<ResponseDto> Responses { get; set; } = new();
    public Dictionary<int, QuestionSummary> QuestionSummaries { get; set; } = new();
}

public class QuestionSummary
{
    public string QuestionText { get; set; } = string.Empty;
    public string? QuestionTextAR { get; set; }
    public Dictionary<string, int> OptionCounts { get; set; } = new();
    public List<string> TextAnswers { get; set; } = new();
}
