using System.ComponentModel.DataAnnotations;
using GoogleForms.Core.DTOs;

namespace GoogleForms.Core.ViewModels;

public class FormEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Form title is required.")]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public string QuestionsJson { get; set; } = "[]";

    public List<QuestionDto> ExistingQuestions { get; set; } = new();
    public int UserId { get; set; }
}
