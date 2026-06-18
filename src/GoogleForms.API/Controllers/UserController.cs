using GoogleForms.Core.Enums;
using GoogleForms.Core.Interfaces;
using GoogleForms.Core.Models;
using GoogleForms.Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GoogleForms.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UserController : ControllerBase
{
    private readonly IUserService _users;

    public UserController(IUserService users) => _users = users;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _users.GetAllUsersAsync();
        return Ok(ApiResponse<List<User>>.Ok(users));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var u = await _users.GetUserByIdAsync(id);
        if (u == null) return NotFound(ApiResponse<User>.Fail($"User {id} not found."));
        return Ok(ApiResponse<User>.Ok(u));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest req)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var user = await _users.CreateUserAsync(req.Username, req.Email, req.Type);
        return CreatedAtAction(nameof(GetById), new { id = user.Id },
            ApiResponse<User>.Ok(user));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _users.DeleteUserAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }
}

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email    { get; set; } = string.Empty;
    public UserType Type   { get; set; } = UserType.Creator;
}
