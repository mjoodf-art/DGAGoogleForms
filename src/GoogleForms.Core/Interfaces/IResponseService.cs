using GoogleForms.Core.DTOs;
using GoogleForms.Core.ViewModels;

namespace GoogleForms.Core.Interfaces;

public interface IResponseService
{
    Task<List<ResponseDto>> GetResponsesByFormIdAsync(int formId);
    Task<ResponseDto?> GetResponseByIdAsync(int id);
    Task<ResponseDto> SubmitResponseAsync(FormSubmitViewModel model, string? ipAddress = null);
    Task<FormResponseViewModel> GetFormResponseSummaryAsync(int formId);
    Task<bool> DeleteResponseAsync(int id);
}
