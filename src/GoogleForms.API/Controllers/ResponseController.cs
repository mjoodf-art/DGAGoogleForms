using GoogleForms.Core.DTOs;
using GoogleForms.Core.Interfaces;
using GoogleForms.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GoogleForms.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ResponseController : ControllerBase
{
    private readonly IResponseService _responses;

    public ResponseController(IResponseService responses) => _responses = responses;

    /// <summary>Get all responses for a specific form.</summary>
    [HttpGet("form/{formId:int}")]
    [ProducesResponseType(typeof(ApiResponse<List<ResponseDto>>), 200)]
    public async Task<IActionResult> GetByForm(int formId)
    {
        var responses = await _responses.GetResponsesByFormIdAsync(formId);
        return Ok(ApiResponse<List<ResponseDto>>.Ok(responses));
    }

    /// <summary>Get aggregated summary (statistics) for a form's responses.</summary>
    [HttpGet("form/{formId:int}/summary")]
    [ProducesResponseType(typeof(ApiResponse<FormResponseViewModel>), 200)]
    public async Task<IActionResult> GetSummary(int formId)
    {
        try
        {
            var summary = await _responses.GetFormResponseSummaryAsync(formId);
            return Ok(ApiResponse<FormResponseViewModel>.Ok(summary));
        }
        catch (KeyNotFoundException)
        {
            return NotFound(ApiResponse<FormResponseViewModel>.Fail($"Form {formId} not found."));
        }
    }

    /// <summary>Get a single response by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ResponseDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var r = await _responses.GetResponseByIdAsync(id);
        if (r == null) return NotFound(ApiResponse<ResponseDto>.Fail($"Response {id} not found."));
        return Ok(ApiResponse<ResponseDto>.Ok(r));
    }

    /// <summary>Submit a new response to a form.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDto>), 400)]
    public async Task<IActionResult> Submit([FromBody] FormSubmitViewModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<ResponseDto>.Fail(
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var result = await _responses.SubmitResponseAsync(model, ip);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<ResponseDto>.Ok(result, "Response submitted successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<ResponseDto>.Fail(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<ResponseDto>.Fail(ex.Message));
        }
    }

    /// <summary>Delete a single response.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _responses.DeleteResponseAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }
}
