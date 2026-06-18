using GoogleForms.Core.Interfaces;
using GoogleForms.Core.ViewModels;
using GoogleForms.Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GoogleForms.Frontend.Controllers;

public class FormController : Controller
{
    private readonly IFormService _formService;
    private readonly IResponseService _responseService;

    public FormController(IFormService formService, IResponseService responseService)
    {
        _formService = formService;
        _responseService = responseService;
    }

    // GET /forms/{token}
    [HttpGet]
    [Route("forms/{token}")]
    public async Task<IActionResult> Take(string token)
    {
        var form = await _formService.GetByShareTokenAsync(token);
        if (form == null || !form.IsActive) return View("NotFound");

        var vm = new FormTakeViewModel
        {
            FormId      = form.Id,
            Title       = form.Title,
            Description = form.Description,
            ShareToken  = token,
            Questions   = form.Questions
                              .OrderBy(q => q.Order)
                              .Select(q => new QuestionInputModel
                              {
                                  QuestionId             = q.Id,
                                  QuestionText           = q.QuestionText,
                                  QuestionTextAR         = q.QuestionTextAR,
                                  QuestionType           = q.QuestionType,
                                  IsRequired             = q.IsRequired,
                                  DataClassification     = q.DataClassification,
                                  Options                = q.Options
                                      .Select(o => new Core.DTOs.OptionDto
                                      {
                                          Id     = o.Id,
                                          TextEN = o.TextEN,
                                          TextAR = o.TextAR
                                      }).ToList()
                              }).ToList()
        };

        return View(vm);
    }

    // POST /forms/{token}
    [HttpPost]
    [Route("forms/{token}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Take(string token, FormTakeViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var form = await _formService.GetByShareTokenAsync(token);
        if (form == null || !form.IsActive) return View("NotFound");

        var submitVm = new FormSubmitViewModel
        {
            FormId    = form.Id,
            Answers   = vm.Answers ?? new List<AnswerDto>()
        };

        await _responseService.SubmitAsync(submitVm);
        return RedirectToAction("ThankYou", new { token });
    }

    // GET /forms/{token}/thankyou
    [HttpGet]
    [Route("forms/{token}/thankyou")]
    public IActionResult ThankYou(string token) => View(model: token);

    // GET /form-not-found
    public IActionResult NotFound() => View();
}
