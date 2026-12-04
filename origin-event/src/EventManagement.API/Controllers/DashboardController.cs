using EventManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventManagement.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Organiser")]
[Route("api/[controller]")]
public class DashboardController(DashboardService dashboard) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    private bool IsAdmin => User.IsInRole("Admin");

    /// <summary>Platform-wide stats (Admin) or organiser-scoped stats.</summary>
    [HttpGet("summary")]
    public Task<Application.DTOs.DashboardSummaryDto> Summary() => dashboard.GetSummaryAsync();

    /// <summary>Attendance report per event.</summary>
    [HttpGet("attendance")]
    public Task<IEnumerable<Application.DTOs.EventAttendanceDto>> Attendance([FromQuery] int? eventId)
        => dashboard.GetAttendanceAsync(eventId, UserId, IsAdmin);

    /// <summary>Events per category.</summary>
    [HttpGet("categories")]
    public Task<IEnumerable<Application.DTOs.CategoryStatsDto>> Categories() => dashboard.GetCategoryStatsAsync();
}
