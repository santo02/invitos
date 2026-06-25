namespace Undangan.Domain.Entities;

public class MediaFile : BaseEntity
{
    public Guid InvitationId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty; // cover, gallery
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty; // image/jpeg, image/png, etc.
    public int Order { get; set; }

    // Navigation
    public Invitation Invitation { get; set; } = null!;
}
