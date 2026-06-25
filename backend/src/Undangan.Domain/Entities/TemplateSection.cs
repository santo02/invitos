using Undangan.Domain.Enums;

namespace Undangan.Domain.Entities;

public class TemplateSection : BaseEntity
{
    public Guid TemplateId { get; set; }
    public SectionType SectionType { get; set; }
    public int Order { get; set; }
    public bool IsEnabled { get; set; } = true;
    public string DefaultContentJson { get; set; } = "{}"; // JSONB - default content for this section

    // Navigation
    public Template Template { get; set; } = null!;
}
