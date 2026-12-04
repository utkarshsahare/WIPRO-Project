using EventManagement.Domain.Enums;

namespace EventManagement.Domain.Entities;

public class Booking
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public Event? Event { get; set; }

    public string ParticipantId { get; set; } = string.Empty;
    public ApplicationUser? Participant { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

    public DateTime BookedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CancelledAt { get; set; }

    // Used to promote the next waitlisted participant on cancellation
    public int? QueuePosition { get; set; }
}
