using EventManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class NotificationsController(INotificationReader notifications) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public Task<IEnumerable<Application.DTOs.NotificationDto>> Get()
        => notifications.GetForUserAsync(UserId);

    [HttpGet("unread-count")]
    public Task<int> UnreadCount() => notifications.GetUnreadCountAsync(UserId);

    [HttpPost("mark-all-read")]
    public async Task<IActionResult> MarkAllRead()
    {
        await notifications.MarkAllReadAsync(UserId);
        return NoContent();
    }
}
