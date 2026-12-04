using EventManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Event> Events => Set<Event>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Event>()
            .HasOne(e => e.Organiser)
            .WithMany()
            .HasForeignKey(e => e.OrganiserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Booking>()
            .HasOne(b => b.Participant)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.ParticipantId)
            .OnDelete(DeleteBehavior.Cascade);

        // One active booking per user per event; cancelled ones are excluded
        // from the unique index so the user may re-register later.
        // BookingStatus: Confirmed=0, Waitlisted=1, Cancelled=2, Attended=3
        builder.Entity<Booking>()
            .HasIndex(b => new { b.EventId, b.ParticipantId })
            .IsUnique()
            .HasFilter("[Status] <> 2");

        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Conference", Description = "Technical conferences" },
            new Category { Id = 2, Name = "Workshop", Description = "Hands-on training workshops" },
            new Category { Id = 3, Name = "Webinar", Description = "Online webinars" },
            new Category { Id = 4, Name = "Hackathon", Description = "Competitive coding events" },
            new Category { Id = 5, Name = "Cultural", Description = "Cultural and social events" },
            new Category { Id = 6, Name = "Training", Description = "Internal training programs" });
    }
}
