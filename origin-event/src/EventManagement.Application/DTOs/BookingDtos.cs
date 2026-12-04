using EventManagement.Domain.Enums;

namespace EventManagement.Application.DTOs;

public record BookingDto(
    int Id, int EventId, string EventTitle, DateTime EventStartDate,
    BookingStatus Status, DateTime BookedAt, int? QueuePosition);

public record BookingResultDto(bool Success, string Message, BookingDto? Booking);

public record BookingActionResult(bool Success, string Message);
