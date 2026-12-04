using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Infrastructure.Data;
using EventManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace EventManagement.Tests;

/// <summary>
/// Booking workflow tests: capacity enforcement, waitlisting, duplicate
/// prevention and waitlist promotion on cancellation.
/// Uses EF Core InMemory + a mocked notification writer.
/// </summary>
public class BookingServiceTests
{
    private static (BookingService svc, AppDbContext db) CreateSut(int capacity, int waitlistCapacity = 2)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(options);

        var organiser = new ApplicationUser { Id = "org-1", UserName = "org" };
        db.Users.Add(organiser);
        db.Events.Add(new Event
        {
            Id = 1, Title = "Test Event", Capacity = capacity,
            WaitlistCapacity = waitlistCapacity, Status = EventStatus.Published,
            OrganiserId = "org-1", CategoryId = 1,
            StartDate = DateTime.UtcNow.AddDays(1), EndDate = DateTime.UtcNow.AddDays(2)
        });
        db.SaveChanges();

        var notifier = new Mock<INotificationWriter>();
        return (new BookingService(db, notifier.Object), db);
    }

    [Fact]
    public async Task Book_Confirms_WhenCapacityAvailable()
    {
        var (svc, _) = CreateSut(capacity: 2);

        var result = await svc.BookAsync(1, "user-a");

        Assert.True(result.Success);
        Assert.Equal(BookingStatus.Confirmed, result.Booking!.Status);
    }

    [Fact]
    public async Task Book_Waitlists_WhenFull_And_AssignsQueuePositions()
    {
        var (svc, _) = CreateSut(capacity: 1);

        await svc.BookAsync(1, "user-a");
        var wl1 = await svc.BookAsync(1, "user-b");
        var wl2 = await svc.BookAsync(1, "user-c");

        Assert.True(wl1.Success);
        Assert.Equal(BookingStatus.Waitlisted, wl1.Booking!.Status);
        Assert.Equal(1, wl1.Booking.QueuePosition);
        Assert.Equal(2, wl2.Booking!.QueuePosition);
    }

    [Fact]
    public async Task Book_Rejects_WhenEventFullAndWaitlistFull()
    {
        var (svc, _) = CreateSut(capacity: 1, waitlistCapacity: 1);

        await svc.BookAsync(1, "user-a"); // confirmed
        await svc.BookAsync(1, "user-b"); // waitlisted
        var third = await svc.BookAsync(1, "user-c"); // rejected

        Assert.False(third.Success);
        Assert.Contains("full", third.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Book_RejectsDuplicateActiveBooking()
    {
        var (svc, _) = CreateSut(capacity: 5);

        await svc.BookAsync(1, "user-a");
        var again = await svc.BookAsync(1, "user-a");

        Assert.False(again.Success);
    }

    [Fact]
    public async Task Book_RejectsNonPublishedEvent()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db = new AppDbContext(options);
        db.Users.Add(new ApplicationUser { Id = "org-1", UserName = "org" });
        db.Events.Add(new Event
        {
            Id = 1, Title = "Draft", Capacity = 10, Status = EventStatus.Draft,
            OrganiserId = "org-1", CategoryId = 1,
            StartDate = DateTime.UtcNow.AddDays(1), EndDate = DateTime.UtcNow.AddDays(2)
        });
        db.SaveChanges();
        var svc = new BookingService(db, Mock.Of<INotificationWriter>());

        var result = await svc.BookAsync(1, "user-a");

        Assert.False(result.Success);
    }

    [Fact]
    public async Task Cancel_PromotesFirstWaitlisted_WhenConfirmedSeatFrees()
    {
        var (svc, db) = CreateSut(capacity: 1);

        var confirmed = (await svc.BookAsync(1, "user-a")).Booking!;
        await svc.BookAsync(1, "user-b"); // waitlist #1
        await svc.BookAsync(1, "user-c"); // waitlist #2

        var cancel = await svc.CancelAsync(confirmed.Id, "user-a");

        Assert.True(cancel.Success);
        var promoted = await db.Bookings.SingleAsync(b => b.ParticipantId == "user-b");
        Assert.Equal(BookingStatus.Confirmed, promoted.Status);
        Assert.Null(promoted.QueuePosition);

        var stillWaiting = await db.Bookings.SingleAsync(b => b.ParticipantId == "user-c");
        Assert.Equal(BookingStatus.Waitlisted, stillWaiting.Status);
        Assert.Equal(2, stillWaiting.QueuePosition);
    }

    [Fact]
    public async Task Cancel_WaitlistedBooking_DoesNotPromoteAnyone()
    {
        var (svc, db) = CreateSut(capacity: 1);

        await svc.BookAsync(1, "user-a");
        var wl = (await svc.BookAsync(1, "user-b")).Booking!;

        var result = await svc.CancelAsync(wl.Id, "user-b");

        Assert.True(result.Success);
        var remaining = await db.Bookings
            .Where(b => b.Status == BookingStatus.Confirmed)
            .ToListAsync();
        Assert.Single(remaining);
        Assert.Equal("user-a", remaining[0].ParticipantId);
    }

    [Fact]
    public async Task Cancel_Rejects_WhenNotOwner()
    {
        var (svc, _) = CreateSut(capacity: 2);
        var booking = (await svc.BookAsync(1, "user-a")).Booking!;

        var result = await svc.CancelAsync(booking.Id, "someone-else");

        Assert.False(result.Success);
    }
}
