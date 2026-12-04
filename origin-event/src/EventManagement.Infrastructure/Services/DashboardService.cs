using EventManagement.Application.DTOs;
using EventManagement.Domain.Enums;
using EventManagement.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EventManagement.Domain.Entities;

namespace EventManagement.Infrastructure.Services;

public class DashboardService(AppDbContext db, UserManager<ApplicationUser> users)
{
    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        return new DashboardSummaryDto(
            await db.Events.CountAsync(),
            await db.Events.CountAsync(e => e.Status == EventStatus.Published),
            await db.Bookings.CountAsync(b => b.Status == BookingStatus.Confirmed),
            await users.Users.CountAsync(),
            await users.GetUsersInRoleAsync("Participant").ContinueWith(t => t.Result.Count),
            await users.GetUsersInRoleAsync("Organiser").ContinueWith(t => t.Result.Count));
    }

    public async Task<IEnumerable<EventAttendanceDto>> GetAttendanceAsync(int? eventId, string? organiserId, bool isAdmin)
    {
        var q = db.Events.Include(e => e.Bookings).AsQueryable();
        if (eventId.HasValue) q = q.Where(e => e.Id == eventId.Value);
        if (!isAdmin && organiserId is not null) q = q.Where(e => e.OrganiserId == organiserId);

        return await q.OrderBy(e => e.StartDate).Select(e => new EventAttendanceDto(
            e.Id, e.Title, e.Status, e.Capacity,
            e.Bookings.Count(b => b.Status == BookingStatus.Confirmed),
            e.Bookings.Count(b => b.Status == BookingStatus.Waitlisted),
            e.Bookings.Count(b => b.Status == BookingStatus.Cancelled),
            e.Bookings.Count(b => b.Status == BookingStatus.Attended)
        )).ToListAsync();
    }

    public async Task<IEnumerable<CategoryStatsDto>> GetCategoryStatsAsync()
        => await db.Categories
            .Select(c => new CategoryStatsDto(c.Name, c.Events.Count))
            .ToListAsync();
}
