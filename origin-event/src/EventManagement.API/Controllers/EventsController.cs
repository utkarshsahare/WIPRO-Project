using EventManagement.Application.DTOs;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class EventsController(IEventService events) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    private bool IsAdmin => User.IsInRole("Admin");
    private bool IsOrganiserOrAdmin => IsAdmin || User.IsInRole("Organiser");

    /// <summary>Public catalogue — any logged-in user; participants primarily.</summary>
    [HttpGet]
    [AllowAnonymous]
    public Task<IEnumerable<EventDto>> GetPublished([FromQuery] string? search, [FromQuery] int? categoryId)
        => events.GetPublishedAsync(search, categoryId);

    /// <summary>Full list incl. drafts — Admin, or an Organiser's own events.</summary>
    [HttpGet("all")]
    [Authorize(Roles = "Admin,Organiser")]
    public Task<IEnumerable<EventDto>> GetAll(
        [FromQuery] EventStatus? status, [FromQuery] string? search,
        [FromQuery] int? categoryId)
        => events.GetAllAsync(status, search, categoryId, IsAdmin ? null : UserId);

    [HttpGet("categories")]
    [AllowAnonymous]
    public Task<IEnumerable<CategoryDto>> Categories() => events.GetCategoriesAsync();

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<EventDto>> Get(int id)
        => await events.GetByIdAsync(id) is { } e ? e : NotFound();

    [HttpPost]
    [Authorize(Roles = "Organiser,Admin")]
    public async Task<ActionResult<EventDto>> Create(EventCreateDto dto)
    {
        var created = await events.CreateAsync(UserId, dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Organiser,Admin")]
    public async Task<IActionResult> Update(int id, EventUpdateDto dto)
        => await events.UpdateAsync(id, UserId, IsAdmin, dto) is { } e ? Ok(e) : NotFound();

    [HttpPost("{id:int}/publish")]
    [Authorize(Roles = "Organiser,Admin")]
    public async Task<IActionResult> Publish(int id)
        => await events.PublishAsync(id, UserId, IsAdmin) ? NoContent() : BadRequest("Only draft events can be published.");

    [HttpPost("{id:int}/cancel")]
    [Authorize(Roles = "Organiser,Admin")]
    public async Task<IActionResult> Cancel(int id)
        => await events.CancelEventAsync(id, UserId, IsAdmin) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Organiser,Admin")]
    public async Task<IActionResult> Delete(int id)
        => await events.DeleteAsync(id, UserId, IsAdmin) ? NoContent() : NotFound();
}
