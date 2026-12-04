using EventManagement.Infrastructure.Data;
using EventManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EventManagement.Tests;

public class EventServiceTests
{
    private static (EventService svc, AppDbContext db) CreateSut()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(options);
        db.Users.Add(new Domain.Entities.ApplicationUser { Id = "org-1", UserName = "org", FullName = "Org One" });
        // CategoryId=1 is a required FK; InMemory uses inner-join semantics for
        // required relationships, so the related row must exist.
        db.Categories.Add(new Domain.Entities.Category { Id = 1, Name = "Workshop" });
        db.SaveChanges();
        return (new EventService(db), db);
    }

    [Fact]
    public async Task Create_SetsDraftStatus_AndOwner()
    {
        var (svc, _) = CreateSut();

        var created = await svc.CreateAsync("org-1", new(
            "New Event", null, 1,
            DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2),
            "Hall A", false, null, 50, 10));

        Assert.Equal(Domain.Enums.EventStatus.Draft, created.Status);
        Assert.Equal("Org One", created.OrganiserName);
    }

    [Fact]
    public async Task Publish_SetsPublishedStatus_OnlyForDrafts()
    {
        var (svc, _) = CreateSut();
        var e = await svc.CreateAsync("org-1", new(
            "E", null, 1, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2),
            null, true, null, 10, 5));

        Assert.True(await svc.PublishAsync(e.Id, "org-1", false));
        Assert.False(await svc.PublishAsync(e.Id, "org-1", false)); // already published
    }

    [Fact]
    public async Task Organiser_CannotModify_OtherOrganisersEvent()
    {
        var (svc, db) = CreateSut();
        db.Users.Add(new Domain.Entities.ApplicationUser { Id = "org-2", UserName = "org2", FullName = "Two" });
        await db.SaveChangesAsync();

        var e = await svc.CreateAsync("org-1", new(
            "E", null, 1, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2),
            null, true, null, 10, 5));

        var updated = await svc.UpdateAsync(e.Id, "org-2", false,
            new("Hijacked", null, null, null, null, null, null, null, null, null));
        Assert.Null(updated);
    }
}
