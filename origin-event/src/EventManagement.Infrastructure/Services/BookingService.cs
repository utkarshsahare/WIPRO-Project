using EventManagement.Application.DTOs;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Services;

public class BookingService(AppDbContext db, INotificationWriter notifier) : IBookingService
{
    private static BookingDto Map(Booking b) => new(
        b.Id, b.EventId, b.Event!.Title, b.Event.StartDate,
        b.Status, b.BookedAt, b.QueuePosition);

    public async Task<BookingResultDto> BookAsync(int eventId, string participantId)
    {
        var ev = await db.Events.Include(e => e.Bookings).FirstOrDefaultAsync(e => e.Id == eventId);
        if (ev is null) return Fail("Event not found.");
        if (ev.Status != EventStatus.Published)
            return Fail("This event is not open for booking.");

        // Enforce one ACTIVE booking per user/event at the database level too,
        // but give a friendly error instead of a DbUpdateException.
        var activeExists = await db.Bookings.AnyAsync(b =>
            b.EventId == eventId && b.ParticipantId == participantId &&
            (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Waitlisted));
        if (activeExists) return Fail("You already have an active booking for this event.");

        Booking booking;
        if (ev.HasCapacity)
        {
            booking = new Booking { EventId = eventId, ParticipantId = participantId, Status = BookingStatus.Confirmed };
            db.Bookings.Add(booking);
            await db.SaveChangesAsync();
            await notifier.NotifyAsync(participantId, NotificationType.BookingConfirmation,
                "Booking confirmed", $"Your seat at '{ev.Title}' is confirmed.", ev.Id);
            return new BookingResultDto(true, "Booking confirmed.", Map(booking));
        }

        if (ev.HasWaitlistCapacity)
        {
            var nextPos = ev.Bookings
                .Where(b => b.Status == BookingStatus.Waitlisted)
                .Select(b => b.QueuePosition ?? 0)
                .DefaultIfEmpty(0)
                .Max() + 1;

            booking = new Booking
            {
                EventId = eventId, ParticipantId = participantId,
                Status = BookingStatus.Waitlisted, QueuePosition = nextPos
            };
            db.Bookings.Add(booking);
            await db.SaveChangesAsync();
            await notifier.NotifyAsync(participantId, NotificationType.BookingConfirmation,
                "Added to waitlist", $"You are #{nextPos} on the waitlist for '{ev.Title}'.", ev.Id);
            return new BookingResultDto(true, $"Event full — you are waitlisted (#{nextPos}).", Map(booking));
        }

        return Fail("Event is full and the waitlist is also full.");
    }

    public async Task<BookingActionResult> CancelAsync(int bookingId, string participantId)
    {
        var booking = await db.Bookings
            .Include(b => b.Event)
            .ThenInclude(e => e!.Bookings)
            .FirstOrDefaultAsync(b => b.Id == bookingId && b.ParticipantId == participantId);
        if (booking is null) return new(false, "Booking not found.");
        if (booking.Status is BookingStatus.Cancelled or BookingStatus.Attended)
            return new(false, "This booking can no longer be cancelled.");

        var wasConfirmed = booking.Status == BookingStatus.Confirmed;

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;
        booking.QueuePosition = null;

        await notifier.NotifyAsync(participantId, NotificationType.Cancellation,
            "Booking cancelled", $"Your registration for '{booking.Event!.Title}' was cancelled.", booking.EventId);

        // If a CONFIRMED seat freed up, promote the first waitlisted participant.
        if (wasConfirmed)
        {
            var next = booking.Event!.Bookings
                .Where(b => b.Status == BookingStatus.Waitlisted)
                .OrderBy(b => b.QueuePosition)
                .FirstOrDefault();
            if (next is not null)
            {
                next.Status = BookingStatus.Confirmed;
                next.QueuePosition = null;
                await notifier.NotifyAsync(next.ParticipantId, NotificationType.WaitlistPromotion,
                    "Promoted from waitlist", $"A seat opened up — you are now confirmed for '{booking.Event.Title}'.", booking.EventId);
            }
        }

        await db.SaveChangesAsync();
        return new(true, "Booking cancelled.");
    }

    public async Task<IEnumerable<BookingDto>> GetMyBookingsAsync(string participantId)
        => await db.Bookings
            .Include(b => b.Event)
            .Where(b => b.ParticipantId == participantId)
            .OrderByDescending(b => b.BookedAt)
            .Select(b => Map(b))
            .ToListAsync();

    public async Task<IEnumerable<BookingDto>> GetEventBookingsAsync(int eventId, string organiserId, bool isAdmin)
    {
        var owned = await db.Events.AnyAsync(e => e.Id == eventId && (isAdmin || e.OrganiserId == organiserId));
        if (!owned) return [];
        return await db.Bookings
            .Include(b => b.Event)
            .Where(b => b.EventId == eventId)
            .OrderBy(b => b.BookedAt)
            .Select(b => Map(b))
            .ToListAsync();
    }

    public async Task<BookingActionResult> MarkAttendedAsync(int bookingId, string organiserId, bool isAdmin)
    {
        var booking = await db.Bookings
            .Include(b => b.Event)
            .FirstOrDefaultAsync(b => b.Id == bookingId && (isAdmin || b.Event!.OrganiserId == organiserId));
        if (booking is null) return new(false, "Booking not found.");
        if (booking.Status != BookingStatus.Confirmed)
            return new(false, "Only confirmed bookings can be marked as attended.");
        booking.Status = BookingStatus.Attended;
        await db.SaveChangesAsync();
        return new(true, "Marked as attended.");
    }

    private static BookingResultDto Fail(string message) => new(false, message, null);
}
