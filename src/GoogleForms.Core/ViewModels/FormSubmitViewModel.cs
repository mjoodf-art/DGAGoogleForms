using System.ComponentModel.DataAnnotations;
using GoogleForms.Core.DTOs;

namespace GoogleForms.Core.ViewModels;

public class FormSubmitViewModel
{
    [Required]
    public int FormId { get; set; }

    public string? RespondentIdentifier { get; set; }

    /// <summary>JSON array of AnswerInputDto from the form taker.</summary>
    [Required]
    public string AnswersJson { get; set; } = "[]";
}

public class AnswerInputDto
{
    public int QuestionId { get; set; }
    public string? Value { get; set; }
    public List<int> SelectedOptionIds { get; set; } = new();
}
