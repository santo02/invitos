namespace Undangan.Domain.Entities;

public class Template : BaseEntity
{
    public Guid EventTypeId { get; set; }
    public Guid ThemeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PreviewImage { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public string PricingType { get; set; } = "free"; // free, premium
    public int ViewCount { get; set; }

    // Navigation
    public EventType EventType { get; set; } = null!;
    public Theme Theme { get; set; } = null!;
    public ICollection<TemplateSection> Sections { get; set; } = new List<TemplateSection>();
}
