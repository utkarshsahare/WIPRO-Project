using EventManagement.Application.DTOs;

namespace EventManagement.Application.Interfaces;

public interface IBookingService
{
    Task<BookingResultDto> BookAsync(int eventId, string participantId);
    Task<BookingActionResult> CancelAsync(int bookingId, string participantId);
    Task<IEnumerable<BookingDto>> GetMyBookingsAsync(string participantId);
    Task<IEnumerable<BookingDto>> GetEventBookingsAsync(int eventId, string organiserId, bool isAdmin);
    Task<BookingActionResult> MarkAttendedAsync(int bookingId, string organiserId, bool isAdmin);
}
