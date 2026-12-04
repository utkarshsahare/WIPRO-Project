using EventManagement.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

/// <summary>Super Admin user & role management.</summary>
[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class AdminController(UserManager<ApplicationUser> users) : ControllerBase
{
    public record UserListItem(string Id, string Username, string Email, string FullName, IList<string> Roles);

    [HttpGet("users")]
    public async Task<IEnumerable<UserListItem>> GetUsers()
    {
        var list = new List<UserListItem>();
        foreach (var u in users.Users.OrderBy(u => u.UserName))
            list.Add(new(u.Id, u.UserName ?? "", u.Email ?? "", u.FullName, await users.GetRolesAsync(u)));
        return list;
    }

    [HttpPost("users/{userId}/roles")]
    public async Task<IActionResult> SetRoles(string userId, [FromBody] IList<string> roleNames)
    {
        var user = await users.FindByIdAsync(userId);
        if (user is null) return NotFound();

        var validRoles = new[] { "Admin", "Organiser", "Participant" };
        if (roleNames.Any(r => !validRoles.Contains(r)))
            return BadRequest($"Roles must be one of: {string.Join(", ", validRoles)}");

        var current = await users.GetRolesAsync(user);
        await users.RemoveFromRolesAsync(user, current);
        await users.AddToRolesAsync(user, roleNames);
        return NoContent();
    }

    [HttpPost("users/{userId}/toggle-lock")]
    public async Task<IActionResult> ToggleLock(string userId)
    {
        var user = await users.FindByIdAsync(userId);
        if (user is null) return NotFound();

        var isLocked = await users.IsLockedOutAsync(user);
        if (isLocked) await users.SetLockoutEndDateAsync(user, null);
        else await users.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        return NoContent();
    }
}
