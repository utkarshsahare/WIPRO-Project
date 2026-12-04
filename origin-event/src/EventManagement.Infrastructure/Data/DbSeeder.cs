using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EventManagement.Infrastructure.Data;

/// <summary>
/// Seeds roles, a demo admin/organiser/participant and sample published events
/// so the app is demo-ready on first run (dev environments).
/// Credentials are documented in the README and MUST be changed in production.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var db = services.GetRequiredService<AppDbContext>();

        foreach (var role in new[] { "Admin", "Organiser", "Participant" })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        var admin = await EnsureUserAsync(users, "admin", "admin@originevent.com", "System Administrator", "Admin@123");
        var organiser = await EnsureUserAsync(users, "organiser", "organiser@originevent.com", "Priya Sharma", "Organiser@123");
        var participant = await EnsureUserAsync(users, "participant", "participant@originevent.com", "Rahul Verma", "Participant@123");

        if (admin is not null && !await users.IsInRoleAsync(admin, "Admin"))
            await users.AddToRoleAsync(admin, "Admin");
        if (organiser is not null && !await users.IsInRoleAsync(organiser, "Organiser"))
            await users.AddToRoleAsync(organiser, "Organiser");
        if (participant is not null && !await users.IsInRoleAsync(participant, "Participant"))
            await users.AddToRoleAsync(participant, "Participant");

        if (await db.Events.AnyAsync()) return;

        var now = DateTime.UtcNow;
        db.Events.AddRange(
            new Event
            {
                Title = ".NET 8 Cloud-Native Workshop",
                Description = "Hands-on workshop covering minimal APIs, containers and Azure deployment.",
                CategoryId = 2, StartDate = now.AddDays(7), EndDate = now.AddDays(7).AddHours(8),
                Venue = "Bangalore — Tower A, Auditorium", IsOnline = false,
                Capacity = 100, Status = EventStatus.Published, PublishedAt = now.AddDays(-3),
                OrganiserId = organiser!.Id
            },
            new Event
            {
                Title = "Global Tech Summit 2026",
                Description = "Annual technical conference with keynote speakers from the industry.",
                CategoryId = 1, StartDate = now.AddDays(30), EndDate = now.AddDays(32),
                Venue = "Hyderabad Convention Centre", IsOnline = false,
                Capacity = 500, Status = EventStatus.Published, PublishedAt = now.AddDays(-10),
                OrganiserId = organiser.Id
            },
            new Event
            {
                Title = "Azure Fundamentals Webinar",
                Description = "Free online webinar on Azure compute, storage and networking basics.",
                CategoryId = 3, StartDate = now.AddDays(3), EndDate = now.AddDays(3).AddHours(2),
                IsOnline = true, OnlineLink = "https://teams.microsoft.com/l/meetup-join/origin-event",
                Capacity = 1000, Status = EventStatus.Published, PublishedAt = now.AddDays(-1),
                OrganiserId = organiser.Id
            },
            new Event
            {
                Title = "Internal Hackathon: AI Edition",
                Description = "Draft — 24-hour internal hackathon focused on AI use cases. Not yet published.",
                CategoryId = 4, StartDate = now.AddDays(45), EndDate = now.AddDays(46),
                Venue = "Pune Campus", IsOnline = false,
                Capacity = 150, Status = EventStatus.Draft,
                OrganiserId = organiser.Id
            });
        await db.SaveChangesAsync();
    }

    private static async Task<ApplicationUser?> EnsureUserAsync(
        UserManager<ApplicationUser> users, string username, string email, string fullName, string password)
    {
        var existing = await users.FindByNameAsync(username);
        if (existing is not null) return existing;

        var user = new ApplicationUser { UserName = username, Email = email, FullName = fullName, EmailConfirmed = true };
        var result = await users.CreateAsync(user, password);
        return result.Succeeded ? user : null;
    }
}
