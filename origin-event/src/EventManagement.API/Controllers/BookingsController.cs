using EventManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BookingsController(IBookingService bookings) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    private bool IsAdmin => User.IsInRole("Admin");

    /// <summary>Participant books a published event (auto-waitlist when full).</summary>
    [HttpPost("events/{eventId:int}")]
    [Authorize(Roles = "Participant,Admin")]
    public async Task<IActionResult> Book(int eventId)
    {
        var result = await bookings.BookAsync(eventId, UserId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Participant cancels their own booking.</summary>
    [HttpDelete("{bookingId:int}")]
    public async Task<IActionResult> Cancel(int bookingId)
    {
        var result = await bookings.CancelAsync(bookingId, UserId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Participant's booking history.</summary>
    [HttpGet("mine")]
    public Task<IEnumerable<Application.DTOs.BookingDto>> Mine()
        => bookings.GetMyBookingsAsync(UserId);

    /// <summary>Organiser/Admin view of one event's registrations.</summary>
    [HttpGet("events/{eventId:int}")]
    [Authorize(Roles = "Organiser,Admin")]
    public Task<IEnumerable<Application.DTOs.BookingDto>> ForEvent(int eventId)
        => bookings.GetEventBookingsAsync(eventId, UserId, IsAdmin);

    /// <summary>Organiser marks a confirmed participant as attended (attendance report).</summary>
    [HttpPost("{bookingId:int}/attend")]
    [Authorize(Roles = "Organiser,Admin")]
    public async Task<IActionResult> MarkAttended(int bookingId)
    {
        var result = await bookings.MarkAttendedAsync(bookingId, UserId, IsAdmin);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
