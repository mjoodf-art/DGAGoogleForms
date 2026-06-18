using System.Text.Json;
using GoogleForms.Core.DTOs;
using GoogleForms.Core.Interfaces;
using GoogleForms.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GoogleForms.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class FormController : ControllerBase
{
    private readonly IFormService _forms;
    private static readonly JsonSerializerOptions _json =
        new() { PropertyNameCaseInsensitive = true };

    public FormController(IFormService forms) => _forms = forms;

    /// <summary>Get all forms, optionally filtered by userId.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<FormDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] int? userId)
    {
        var forms = await _forms.GetAllFormsAsync(userId);
        return Ok(ApiResponse<List<FormDto>>.Ok(forms));
    }

    /// <summary>Get a single form by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<FormDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var form = await _forms.GetFormByIdAsync(id);
        if (form == null) return NotFound(ApiResponse<FormDto>.Fail($"Form {id} not found."));
        return Ok(ApiResponse<FormDto>.Ok(form));
    }

    /// <summary>Get a form by its public share token (for external respondents).</summary>
    [HttpGet("share/{token}")]
    [ProducesResponseType(typeof(ApiResponse<FormDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetByToken(string token)
    {
        var form = await _forms.GetFormByShareTokenAsync(token);
        if (form == null) return NotFound(ApiResponse<FormDto>.Fail("Form not found or inactive."));
        return Ok(ApiResponse<FormDto>.Ok(form));
    }

    /// <summary>Create a new form with questions.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<FormDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<FormDto>), 400)]
    public async Task<IActionResult> Create([FromBody] FormCreateApiRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<FormDto>.Fail(
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        var vm = new FormCreateViewModel
        {
            Title       = request.Title,
            Description = request.Description,
            IsActive    = request.IsActive,
            UserId      = request.UserId
        };

        var questions = request.Questions ?? new();
        var form = await _forms.CreateFormAsync(vm, questions);
        return CreatedAtAction(nameof(GetById), new { id = form.Id },
            ApiResponse<FormDto>.Ok(form, "Form created successfully."));
    }

    /// <summary>Update an existing form.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<FormDto>), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Update(int id, [FromBody] FormUpdateApiRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<FormDto>.Fail(
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        var vm = new FormEditViewModel
        {
            Id          = id,
            Title       = request.Title,
            Description = request.Description,
            IsActive    = request.IsActive,
            UserId      = request.UserId
        };

        var form = await _forms.UpdateFormAsync(id, vm, request.Questions ?? new());
        if (form == null) return NotFound(ApiResponse<FormDto>.Fail($"Form {id} not found."));
        return Ok(ApiResponse<FormDto>.Ok(form, "Form updated."));
    }

    /// <summary>Toggle a form's active status.</summary>
    [HttpPatch("{id:int}/toggle")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Toggle(int id)
    {
        var ok = await _forms.ToggleActiveAsync(id);
        if (!ok) return NotFound(ApiResponse<bool>.Fail($"Form {id} not found."));
        return Ok(ApiResponse<bool>.Ok(true, "Form status toggled."));
    }

    /// <summary>Delete a form and all its responses.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _forms.DeleteFormAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }

    /// <summary>Regenerate the public share link token.</summary>
    [HttpPost("{id:int}/share-token")]
    [ProducesResponseType(typeof(ApiResponse<string>), 200)]
    public async Task<IActionResult> RegenerateToken(int id)
    {
        try
        {
            var token = await _forms.GenerateShareTokenAsync(id);
            return Ok(ApiResponse<string>.Ok(token, "Share token regenerated."));
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }
}

// ---- API Request Models ----
public class FormCreateApiRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int UserId { get; set; } = 1;
    public List<QuestionInputModel>? Questions { get; set; }
}

public class FormUpdateApiRequest : FormCreateApiRequest { }
