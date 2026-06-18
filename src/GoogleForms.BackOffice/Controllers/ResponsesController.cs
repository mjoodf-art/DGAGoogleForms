using GoogleForms.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GoogleForms.BackOffice.Controllers;

public class ResponsesController : Controller
{
    private readonly IResponseService _responses;
    private readonly IFormService     _forms;

    public ResponsesController(IResponseService responses, IFormService forms)
    {
        _responses = responses;
        _forms     = forms;
    }

    public async Task<IActionResult> Index(int formId)
    {
        var summary = await _responses.GetFormResponseSummaryAsync(formId);
        return View(summary);
    }

    public async Task<IActionResult> Details(int id)
    {
        var resp = await _responses.GetResponseByIdAsync(id);
        if (resp == null) return NotFound();
        return View(resp);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, int formId)
    {
        await _responses.DeleteResponseAsync(id);
        TempData["Success"] = "Response deleted.";
        return RedirectToAction(nameof(Index), new { formId });
    }
}
