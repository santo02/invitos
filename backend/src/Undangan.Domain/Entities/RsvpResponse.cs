using Undangan.Domain.Enums;

namespace Undangan.Domain.Entities;

public class RsvpResponse : BaseEntity
{
    public Guid InvitationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public AttendanceStatus Attendance { get; set; }
    public int? GuestCount { get; set; }
    public string? Message { get; set; }

    // Navigation
    public Invitation Invitation { get; set; } = null!;
}
