using Undangan.Domain.Enums;

namespace Undangan.Domain.Entities;

public class GuestbookEntry : BaseEntity
{
    public Guid InvitationId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public GuestbookEntryStatus Status { get; set; } = GuestbookEntryStatus.Pending;
    public string? PreviousMessage { get; set; } // Track revision history
    public int RevisionCount { get; set; }
    public Guid? RejectedEntryId { get; set; } // If this is a revision of a rejected entry

    // Navigation
    public Invitation Invitation { get; set; } = null!;
}
