using EventManagement.Application.DTOs;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Services;

public class EventService(AppDbContext db) : IEventService
{
    private static EventDto Map(Event e) => new(
        e.Id, e.Title, e.Description, e.CategoryId, e.Category?.Name,
        e.StartDate, e.EndDate, e.Venue, e.IsOnline, e.OnlineLink,
        e.Capacity, e.WaitlistCapacity, e.Status,
        e.Organiser?.FullName,
        e.ConfirmedCount, e.WaitlistedCount, e.PublishedAt);

    private IQueryable<Event> Query() => db.Events
        .Include(e => e.Category)
        .Include(e => e.Organiser)
        .Include(e => e.Bookings);

    private static IQueryable<Event> ApplyFilters(IQueryable<Event> q, EventStatus? status, string? search, int? categoryId, string? organiserId)
    {
        if (status.HasValue) q = q.Where(e => e.Status == status.Value);
        if (categoryId.HasValue) q = q.Where(e => e.CategoryId == categoryId.Value);
        if (organiserId is not null) q = q.Where(e => e.OrganiserId == organiserId);
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(e => e.Title.Contains(search) || (e.Description != null && e.Description.Contains(search)));
        return q;
    }

    public async Task<IEnumerable<EventDto>> GetPublishedAsync(string? search, int? categoryId)
        => await ApplyFilters(Query().Where(e => e.Status == EventStatus.Published), null, search, categoryId, null)
            .OrderBy(e => e.StartDate)
            .Select(e => Map(e))
            .ToListAsync();

    public async Task<IEnumerable<EventDto>> GetAllAsync(EventStatus? status, string? search, int? categoryId, string? organiserId)
        => await ApplyFilters(Query(), status, search, categoryId, organiserId)
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => Map(e))
            .ToListAsync();

    public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
        => await db.Categories.OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .ToListAsync();

    public async Task<EventDto?> GetByIdAsync(int id)
        => await Query().Where(e => e.Id == id).Select(e => Map(e)).FirstOrDefaultAsync();

    public async Task<EventDto> CreateAsync(string organiserId, EventCreateDto dto)
    {
        var e = new Event
        {
            Title = dto.Title,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Venue = dto.Venue,
            IsOnline = dto.IsOnline,
            OnlineLink = dto.OnlineLink,
            Capacity = dto.Capacity,
            WaitlistCapacity = dto.WaitlistCapacity,
            OrganiserId = organiserId,
            Status = EventStatus.Draft
        };
        db.Events.Add(e);
        await db.SaveChangesAsync();
        return (await GetByIdAsync(e.Id))!;
    }

    private async Task<Event?> OwnedEventAsync(int id, string organiserId, bool isAdmin)
        => await db.Events.FirstOrDefaultAsync(e => e.Id == id && (isAdmin || e.OrganiserId == organiserId));

    public async Task<EventDto?> UpdateAsync(int id, string organiserId, bool isAdmin, EventUpdateDto dto)
    {
        var e = await OwnedEventAsync(id, organiserId, isAdmin);
        if (e is null) return null;

        if (dto.Title is not null) e.Title = dto.Title;
        if (dto.Description is not null) e.Description = dto.Description;
        if (dto.CategoryId.HasValue) e.CategoryId = dto.CategoryId.Value;
        if (dto.StartDate.HasValue) e.StartDate = dto.StartDate.Value;
        if (dto.EndDate.HasValue) e.EndDate = dto.EndDate.Value;
        if (dto.Venue is not null) e.Venue = dto.Venue;
        if (dto.IsOnline.HasValue) e.IsOnline = dto.IsOnline.Value;
        if (dto.OnlineLink is not null) e.OnlineLink = dto.OnlineLink;
        if (dto.Capacity.HasValue) e.Capacity = dto.Capacity.Value;
        if (dto.WaitlistCapacity.HasValue) e.WaitlistCapacity = dto.WaitlistCapacity.Value;

        await db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> PublishAsync(int id, string organiserId, bool isAdmin)
    {
        var e = await OwnedEventAsync(id, organiserId, isAdmin);
        if (e is null || e.Status != EventStatus.Draft) return false;
        e.Status = EventStatus.Published;
        e.PublishedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelEventAsync(int id, string organiserId, bool isAdmin)
    {
        var e = await OwnedEventAsync(id, organiserId, isAdmin);
        if (e is null || e.Status == EventStatus.Cancelled) return false;
        e.Status = EventStatus.Cancelled;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string organiserId, bool isAdmin)
    {
        var e = await OwnedEventAsync(id, organiserId, isAdmin);
        if (e is null) return false;
        db.Events.Remove(e);
        await db.SaveChangesAsync();
        return true;
    }
}
