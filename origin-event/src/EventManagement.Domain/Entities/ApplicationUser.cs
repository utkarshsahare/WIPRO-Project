using Microsoft.AspNetCore.Identity;

namespace EventManagement.Domain.Entities;

// Extends ASP.NET Core Identity user with profile fields.
// Lives in Domain so every layer can reference it; the Identity package
// dependency is the one pragmatic concession made for capstone simplicity.
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
