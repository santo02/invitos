namespace Undangan.Domain.Entities;

public class EventType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconName { get; set; } // Material symbol icon name
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Template> Templates { get; set; } = new List<Template>();
}
