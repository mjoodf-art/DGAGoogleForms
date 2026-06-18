using System.Text.Json;
using GoogleForms.Core.DTOs;
using GoogleForms.Core.Interfaces;
using GoogleForms.Core.Models;
using GoogleForms.Core.ViewModels;
using GoogleForms.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GoogleForms.Infrastructure.Services;

public class FormService : IFormService
{
    private readonly ApplicationDbContext _db;

    public FormService(ApplicationDbContext db) => _db = db;

    public async Task<List<FormDto>> GetAllFormsAsync(int? userId = null)
    {
        var query = _db.Forms
            .Include(f => f.User)
            .Include(f => f.Responses)
            .Include(f => f.Questions).ThenInclude(q => q.Options)
            .AsNoTracking();

        if (userId.HasValue)
            query = query.Where(f => f.UserId == userId.Value);

        var forms = await query.OrderByDescending(f => f.CreatedAt).ToListAsync();
        return forms.Select(MapToDto).ToList();
    }

    public async Task<FormDto?> GetFormByIdAsync(int id)
    {
        var form = await _db.Forms
            .Include(f => f.User)
            .Include(f => f.Responses)
            .Include(f => f.Questions.OrderBy(q => q.Order))
                .ThenInclude(q => q.Options.OrderBy(o => o.Order))
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id);

        return form == null ? null : MapToDto(form);
    }

    public async Task<FormDto?> GetFormByShareTokenAsync(string token)
    {
        var form = await _db.Forms
            .Include(f => f.User)
            .Include(f => f.Questions.OrderBy(q => q.Order))
                .ThenInclude(q => q.Options.OrderBy(o => o.Order))
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.ShareToken == token && f.IsActive);

        return form == null ? null : MapToDto(form);
    }

    public async Task<FormDto> CreateFormAsync(FormCreateViewModel model,
        List<QuestionInputModel> questions)
    {
        var form = new Form
        {
            Title       = model.Title,
            Description = model.Description,
            UserId      = model.UserId,
            IsActive    = model.IsActive,
            CreatedAt   = DateTime.UtcNow,
            ShareToken  = Guid.NewGuid().ToString("N")[..12]
        };

        _db.Forms.Add(form);
        await _db.SaveChangesAsync();

        await SaveQuestionsAsync(form.Id, questions);
        await _db.SaveChangesAsync();

        return (await GetFormByIdAsync(form.Id))!;
    }

    public async Task<FormDto?> UpdateFormAsync(int id, FormEditViewModel model,
        List<QuestionInputModel> questions)
    {
        var form = await _db.Forms.FindAsync(id);
        if (form == null) return null;

        form.Title       = model.Title;
        form.Description = model.Description;
        form.IsActive    = model.IsActive;
        form.UpdatedAt   = DateTime.UtcNow;

        // Replace all questions
        var oldQuestions = _db.Questions.Where(q => q.FormId == id);
        _db.Questions.RemoveRange(oldQuestions);
        await _db.SaveChangesAsync();

        await SaveQuestionsAsync(id, questions);
        await _db.SaveChangesAsync();

        return await GetFormByIdAsync(id);
    }

    public async Task<bool> DeleteFormAsync(int id)
    {
        var form = await _db.Forms.FindAsync(id);
        if (form == null) return false;
        _db.Forms.Remove(form);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var form = await _db.Forms.FindAsync(id);
        if (form == null) return false;
        form.IsActive = !form.IsActive;
        form.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<string> GenerateShareTokenAsync(int formId)
    {
        var form = await _db.Forms.FindAsync(formId);
        if (form == null) throw new KeyNotFoundException($"Form {formId} not found.");
        form.ShareToken = Guid.NewGuid().ToString("N")[..12];
        await _db.SaveChangesAsync();
        return form.ShareToken;
    }

    // -------------------------------------------------------
    private async Task SaveQuestionsAsync(int formId, List<QuestionInputModel> inputs)
    {
        for (int i = 0; i < inputs.Count; i++)
        {
            var inp = inputs[i];
            var q = new Question
            {
                FormId             = formId,
                QuestionText       = inp.QuestionText,
                QuestionTextAR     = inp.QuestionTextAR,
                QuestionType       = inp.QuestionType,
                DataClassification = inp.DataClassification,
                IsRequired         = inp.IsRequired,
                Order              = i + 1
            };
            _db.Questions.Add(q);
            await _db.SaveChangesAsync();   // get q.Id

            for (int j = 0; j < inp.Options.Count; j++)
            {
                var opt = inp.Options[j];
                _db.QuestionOptions.Add(new QuestionOption
                {
                    QuestionId  = q.Id,
                    OptionText  = opt.OptionText,
                    OptionTextAR = opt.OptionTextAR,
                    Order       = j + 1
                });
            }
        }
    }

    private static FormDto MapToDto(Form f) => new()
    {
        Id                 = f.Id,
        Title              = f.Title,
        Description        = f.Description,
        CreatedAt          = f.CreatedAt,
        UpdatedAt          = f.UpdatedAt,
        UserId             = f.UserId,
        CreatedByUsername  = f.User?.Username ?? string.Empty,
        IsActive           = f.IsActive,
        ShareToken         = f.ShareToken,
        ResponseCount      = f.Responses?.Count ?? 0,
        Questions          = f.Questions?.OrderBy(q => q.Order).Select(q => new QuestionDto
        {
            Id                 = q.Id,
            FormId             = q.FormId,
            QuestionText       = q.QuestionText,
            QuestionTextAR     = q.QuestionTextAR,
            QuestionType       = q.QuestionType,
            DataClassification = q.DataClassification,
            IsRequired         = q.IsRequired,
            Order              = q.Order,
            Options            = q.Options?.OrderBy(o => o.Order).Select(o => new OptionDto
            {
                Id          = o.Id,
                OptionText  = o.OptionText,
                OptionTextAR = o.OptionTextAR,
                Order       = o.Order
            }).ToList() ?? new()
        }).ToList() ?? new()
    };
}
