using GoogleForms.Core.Interfaces;
using GoogleForms.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GoogleForms.BackOffice.Controllers;

public class DashboardController : Controller
{
    private readonly IFormService    _forms;
    private readonly IResponseService _responses;

    public DashboardController(IFormService forms, IResponseService responses)
    {
        _forms     = forms;
        _responses = responses;
    }

    public async Task<IActionResult> Index()
    {
        int uid = GetCurrentUserId();
        var forms = await _forms.GetAllFormsAsync(uid);

        // Count this month's responses across all forms
        int thisMonth = 0;
        int totalResp = 0;
        foreach (var f in forms)
        {
            totalResp += f.ResponseCount;
            // would need per-form date info – use response count as proxy for demo
        }

        var vm = new DashboardViewModel
        {
            TotalForms           = forms.Count,
            ActiveForms          = forms.Count(f => f.IsActive),
            TotalResponses       = totalResp,
            ThisMonthResponses   = thisMonth,
            RecentForms          = forms.Take(10).ToList(),
            CurrentUserId        = uid,
            CurrentUsername      = GetCurrentUsername()
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleForm(int id)
    {
        await _forms.ToggleActiveAsync(id);
        TempData["Success"] = "Form status updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteForm(int id)
    {
        await _forms.DeleteFormAsync(id);
        TempData["Success"] = "Form deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    // Simulated session user — replace with real auth in production
    private int    GetCurrentUserId()   => HttpContext.Session.GetInt32("UserId")    ?? 1;
    private string GetCurrentUsername() => HttpContext.Session.GetString("Username") ?? "admin";
}
