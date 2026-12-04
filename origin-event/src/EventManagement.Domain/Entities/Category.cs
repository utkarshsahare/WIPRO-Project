namespace EventManagement.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;   // e.g. Conference, Workshop, Webinar
    public string? Description { get; set; }
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
