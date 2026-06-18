using System.Text.Json;
using GoogleForms.Core.DTOs;
using GoogleForms.Core.Enums;
using GoogleForms.Core.Interfaces;
using GoogleForms.Core.Models;
using GoogleForms.Core.ViewModels;
using GoogleForms.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GoogleForms.Infrastructure.Services;

public class ResponseService : IResponseService
{
    private readonly ApplicationDbContext _db;
    private readonly IEncryptionService _enc;
    private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

    public ResponseService(ApplicationDbContext db, IEncryptionService enc)
    {
        _db  = db;
        _enc = enc;
    }

    public async Task<List<ResponseDto>> GetResponsesByFormIdAsync(int formId)
    {
        var responses = await _db.Responses
            .Include(r => r.Form)
            .Where(r => r.FormId == formId)
            .OrderByDescending(r => r.SubmittedAt)
            .AsNoTracking()
            .ToListAsync();

        return responses.Select(r => MapToDto(r)).ToList();
    }

    public async Task<ResponseDto?> GetResponseByIdAsync(int id)
    {
        var r = await _db.Responses.Include(r => r.Form)
            .AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
        return r == null ? null : MapToDto(r);
    }

    public async Task<ResponseDto> SubmitResponseAsync(FormSubmitViewModel model,
        string? ipAddress = null)
    {
        // Load form questions for metadata
        var form = await _db.Forms
            .Include(f => f.Questions.OrderBy(q => q.Order))
                .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(f => f.Id == model.FormId)
            ?? throw new KeyNotFoundException($"Form {model.FormId} not found.");

        if (!form.IsActive)
            throw new InvalidOperationException("This form is no longer accepting responses.");

        var inputs = JsonSerializer.Deserialize<List<AnswerInputDto>>(
            model.AnswersJson, _json) ?? new();

        var answers = new List<AnswerDto>();
        foreach (var q in form.Questions)
        {
            var input = inputs.FirstOrDefault(i => i.QuestionId == q.Id);
            var answer = new AnswerDto
            {
                QuestionId         = q.Id,
                QuestionText       = q.QuestionText,
                QuestionTextAR     = q.QuestionTextAR,
                QuestionType       = q.QuestionType,
                DataClassification = q.DataClassification
            };

            if (input != null)
            {
                if (q.QuestionType == QuestionType.Text)
                {
                    // Encrypt if classified
                    var val = input.Value ?? string.Empty;
                    answer.Value = q.DataClassification >= DataClassification.Confidential
                        ? _enc.Encrypt(val) : val;
                }
                else
                {
                    answer.SelectedOptionIds = input.SelectedOptionIds;
                    answer.SelectedOptionTexts = q.Options
                        .Where(o => input.SelectedOptionIds.Contains(o.Id))
                        .Select(o => o.OptionText)
                        .ToList();
                    answer.Value = string.Join(", ", answer.SelectedOptionTexts);
                }
            }
            answers.Add(answer);
        }

        var response = new FormResponse
        {
            FormId                = model.FormId,
            SubmittedAt           = DateTime.UtcNow,
            AnswersJson           = JsonSerializer.Serialize(answers),
            RespondentIdentifier  = model.RespondentIdentifier,
            IpAddress             = ipAddress
        };

        _db.Responses.Add(response);
        await _db.SaveChangesAsync();

        return MapToDto(response, form.Title);
    }

    public async Task<FormResponseViewModel> GetFormResponseSummaryAsync(int formId)
    {
        var form = await _db.Forms
            .Include(f => f.User)
            .Include(f => f.Questions.OrderBy(q => q.Order))
                .ThenInclude(q => q.Options)
            .Include(f => f.Responses)
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == formId)
            ?? throw new KeyNotFoundException();

        var formDto = new FormDto
        {
            Id = form.Id, Title = form.Title, Description = form.Description,
            CreatedAt = form.CreatedAt, UserId = form.UserId,
            CreatedByUsername = form.User?.Username ?? "",
            IsActive = form.IsActive, ResponseCount = form.Responses.Count
        };

        var responses = await GetResponsesByFormIdAsync(formId);

        var summaries = new Dictionary<int, QuestionSummary>();
        foreach (var q in form.Questions)
        {
            summaries[q.Id] = new QuestionSummary
            {
                QuestionText   = q.QuestionText,
                QuestionTextAR = q.QuestionTextAR
            };
        }

        foreach (var resp in responses)
        {
            foreach (var ans in resp.Answers)
            {
                if (!summaries.ContainsKey(ans.QuestionId)) continue;
                var s = summaries[ans.QuestionId];

                if (ans.QuestionType == QuestionType.Text)
                {
                    var displayVal = ans.DataClassification >= DataClassification.Confidential
                        ? _enc.Decrypt(ans.Value ?? "") : (ans.Value ?? "");
                    if (!string.IsNullOrEmpty(displayVal))
                        s.TextAnswers.Add(displayVal);
                }
                else
                {
                    foreach (var opt in ans.SelectedOptionTexts)
                        s.OptionCounts[opt] = s.OptionCounts.GetValueOrDefault(opt) + 1;
                }
            }
        }

        return new FormResponseViewModel
        {
            Form              = formDto,
            TotalResponses    = responses.Count,
            Responses         = responses,
            QuestionSummaries = summaries
        };
    }

    public async Task<bool> DeleteResponseAsync(int id)
    {
        var r = await _db.Responses.FindAsync(id);
        if (r == null) return false;
        _db.Responses.Remove(r);
        await _db.SaveChangesAsync();
        return true;
    }

    private ResponseDto MapToDto(FormResponse r, string? formTitle = null)
    {
        var answers = JsonSerializer.Deserialize<List<AnswerDto>>(r.AnswersJson, _json) ?? new();
        return new ResponseDto
        {
            Id                   = r.Id,
            FormId               = r.FormId,
            FormTitle            = formTitle ?? r.Form?.Title ?? string.Empty,
            SubmittedAt          = r.SubmittedAt,
            RespondentIdentifier = r.RespondentIdentifier,
            Answers              = answers
        };
    }
}
