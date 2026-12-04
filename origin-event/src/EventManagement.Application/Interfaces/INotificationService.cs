using EventManagement.Application.DTOs;
using EventManagement.Domain.Enums;

namespace EventManagement.Application.Interfaces;

public interface INotificationReader
{
    Task<IEnumerable<NotificationDto>> GetForUserAsync(string userId);
    Task<int> GetUnreadCountAsync(string userId);
    Task MarkAllReadAsync(string userId);
}

public interface INotificationWriter
{
    Task NotifyAsync(string userId, NotificationType type, string title, string message, int? eventId = null);
    Task NotifyManyAsync(IEnumerable<string> userIds, NotificationType type, string title, string message, int? eventId = null);
}
