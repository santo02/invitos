using Undangan.Domain.Enums;

namespace Undangan.Domain.Entities;

public class Invitation : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid TemplateId { get; set; }
    public Guid EventTypeId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public InvitationStatus Status { get; set; } = InvitationStatus.Draft;
    public string EventDataJson { get; set; } = "{}"; // JSONB - event-specific data
    public string ThemeOverrideJson { get; set; } = "{}"; // JSONB - user theme overrides
    public string PreviewToken { get; set; } = Guid.NewGuid().ToString("N");
    public DateTime? PublishedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Navigation
    public ApplicationUser User { get; set; } = null!;
    public Template Template { get; set; } = null!;
    public EventType EventType { get; set; } = null!;
    public ICollection<InvitationSection> Sections { get; set; } = new List<InvitationSection>();
    public ICollection<RsvpResponse> RsvpResponses { get; set; } = new List<RsvpResponse>();
    public ICollection<GuestbookEntry> GuestbookEntries { get; set; } = new List<GuestbookEntry>();
    public ICollection<MediaFile> MediaFiles { get; set; } = new List<MediaFile>();
}
