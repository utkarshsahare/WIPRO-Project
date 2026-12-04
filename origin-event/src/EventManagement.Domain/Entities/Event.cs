using System.ComponentModel.DataAnnotations;
using EventManagement.Domain.Enums;

namespace EventManagement.Domain.Entities;

public class Event
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [MaxLength(200)]
    public string? Venue { get; set; }

    public bool IsOnline { get; set; }
    public string? OnlineLink { get; set; }

    public int Capacity { get; set; }
    public int WaitlistCapacity { get; set; } = 20;

    public EventStatus Status { get; set; } = EventStatus.Draft;

    // Owner organiser
    public string OrganiserId { get; set; } = string.Empty;
    public ApplicationUser? Organiser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    // ---- Derived helpers (not mapped) ----
    public int ConfirmedCount => Bookings.Count(b => b.Status == BookingStatus.Confirmed);
    public int WaitlistedCount => Bookings.Count(b => b.Status == BookingStatus.Waitlisted);
    public bool HasCapacity => ConfirmedCount < Capacity;
    public bool HasWaitlistCapacity => WaitlistedCount < WaitlistCapacity;
}
