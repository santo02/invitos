using Undangan.Domain.Enums;

namespace Undangan.Domain.Entities;

public class InvitationSection : BaseEntity
{
    public Guid InvitationId { get; set; }
    public SectionType SectionType { get; set; }
    public int Order { get; set; }
    public bool IsEnabled { get; set; } = true;
    public string ContentJson { get; set; } = "{}"; // JSONB - section content

    // Navigation
    public Invitation Invitation { get; set; } = null!;
}
