using EventManagement.Application.DTOs;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Services;

public class NotificationService(AppDbContext db) : INotificationReader, INotificationWriter
{
    public async Task<IEnumerable<NotificationDto>> GetForUserAsync(string userId)
        => await db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto(n.Id, n.Type, n.Title, n.Message, n.EventId, n.IsRead, n.CreatedAt))
            .ToListAsync();

    public Task<int> GetUnreadCountAsync(string userId)
        => db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

    public async Task MarkAllReadAsync(string userId)
    {
        await db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
    }

    public async Task NotifyAsync(string userId, NotificationType type, string title, string message, int? eventId = null)
    {
        db.Notifications.Add(new Notification
        {
            UserId = userId, Type = type, Title = title, Message = message, EventId = eventId
        });
        await db.SaveChangesAsync();
    }

    public async Task NotifyManyAsync(IEnumerable<string> userIds, NotificationType type, string title, string message, int? eventId = null)
    {
        db.Notifications.AddRange(userIds.Select(uid => new Notification
        {
            UserId = uid, Type = type, Title = title, Message = message, EventId = eventId
        }));
        await db.SaveChangesAsync();
    }
}
