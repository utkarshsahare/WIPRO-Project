using EventManagement.Domain.Enums;

namespace EventManagement.Application.DTOs;

public record NotificationDto(
    int Id, NotificationType Type, string Title, string Message,
    int? EventId, bool IsRead, DateTime CreatedAt);
