using System.Text.Json;
using GoogleForms.Core.Interfaces;
using GoogleForms.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GoogleForms.BackOffice.Controllers;

public class FormBuilderController : Controller
{
    private readonly IFormService _forms;
    private static readonly JsonSerializerOptions _json =
        new() { PropertyNameCaseInsensitive = true };

    public FormBuilderController(IFormService forms) => _forms = forms;

    // ---- Create ----
    [HttpGet]
    public IActionResult Create() => View(new FormCreateViewModel { UserId = GetUserId() });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FormCreateViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var questions = ParseQuestions(vm.QuestionsJson);
        vm.UserId = GetUserId();

        var form = await _forms.CreateFormAsync(vm, questions);
        TempData["Success"] = $"Form "{form.Title}" created successfully!";
        return RedirectToAction("Index", "Dashboard");
    }

    // ---- Edit ----
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var form = await _forms.GetFormByIdAsync(id);
        if (form == null) return NotFound();

        var vm = new FormEditViewModel
        {
            Id                = form.Id,
            Title             = form.Title,
            Description       = form.Description,
            IsActive          = form.IsActive,
            ExistingQuestions = form.Questions,
            UserId            = GetUserId()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FormEditViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var questions = ParseQuestions(vm.QuestionsJson);
        var form = await _forms.UpdateFormAsync(id, vm, questions);
        if (form == null) return NotFound();

        TempData["Success"] = "Form updated successfully!";
        return RedirectToAction("Index", "Dashboard");
    }

    // ---- Preview ----
    [HttpGet]
    public async Task<IActionResult> Preview(int id)
    {
        var form = await _forms.GetFormByIdAsync(id);
        if (form == null) return NotFound();
        var vm = new FormTakeViewModel
        {
            FormId      = form.Id,
            Title       = form.Title,
            Description = form.Description,
            Questions   = form.Questions,
            ShareToken  = form.ShareToken
        };
        return View(vm);
    }

    // ---- Share Token ----
    [HttpPost]
    public async Task<IActionResult> RegenerateToken(int id)
    {
        var token = await _forms.GenerateShareTokenAsync(id);
        TempData["ShareToken"] = token;
        TempData["Success"]    = "Share link regenerated.";
        return RedirectToAction(nameof(Edit), new { id });
    }

    // ---- Helpers ----
    private List<QuestionInputModel> ParseQuestions(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new();
        try { return JsonSerializer.Deserialize<List<QuestionInputModel>>(json, _json) ?? new(); }
        catch { return new(); }
    }

    private int GetCurrentUserId() => HttpContext.Session.GetInt32("UserId") ?? 1;
    private int GetUserId()        => GetCurrentUserId();
}
