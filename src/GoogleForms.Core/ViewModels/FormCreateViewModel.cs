using System.ComponentModel.DataAnnotations;
using GoogleForms.Core.Enums;

namespace GoogleForms.Core.ViewModels;

public class FormCreateViewModel
{
    [Required(ErrorMessage = "Form title is required.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be 3-200 characters.")]
    [Display(Name = "Form Title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description must be under 1000 characters.")]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    /// <summary>JSON-serialised list of QuestionInputModel from the form builder UI.</summary>
    public string QuestionsJson { get; set; } = "[]";

    public int UserId { get; set; } = 1;   // Set from session in controller
}
