using GoogleForms.Core.DTOs;
using GoogleForms.Core.ViewModels;

namespace GoogleForms.Core.Interfaces;

public interface IFormService
{
    Task<List<FormDto>> GetAllFormsAsync(int? userId = null);
    Task<FormDto?> GetFormByIdAsync(int id);
    Task<FormDto?> GetFormByShareTokenAsync(string token);
    Task<FormDto> CreateFormAsync(FormCreateViewModel model, List<QuestionInputModel> questions);
    Task<FormDto?> UpdateFormAsync(int id, FormEditViewModel model, List<QuestionInputModel> questions);
    Task<bool> DeleteFormAsync(int id);
    Task<bool> ToggleActiveAsync(int id);
    Task<string> GenerateShareTokenAsync(int formId);
}
