using GoogleForms.Core.Enums;

namespace GoogleForms.Core.DTOs;

public class AnswerDto
{
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? QuestionTextAR { get; set; }
    public QuestionType QuestionType { get; set; }
    public DataClassification DataClassification { get; set; }

    /// <summary>Single text answer or comma-joined selected option values.</summary>
    public string? Value { get; set; }

    /// <summary>Selected option IDs for Checkbox questions.</summary>
    public List<int> SelectedOptionIds { get; set; } = new();

    /// <summary>Display labels of selected options.</summary>
    public List<string> SelectedOptionTexts { get; set; } = new();
}
