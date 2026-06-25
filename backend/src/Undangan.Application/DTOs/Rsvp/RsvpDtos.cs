using System.ComponentModel.DataAnnotations;

namespace Undangan.Application.DTOs.Rsvp;

// Public RSVP submission
public record SubmitRsvpRequest(
    [Required, StringLength(200)] string Name,
    [Phone, StringLength(20)] string? Phone,
    [Required] string Attendance, // "Attending", "NotAttending", "Maybe"
    [Range(1, 10)] int? GuestCount,
    [StringLength(500)] string? Message
);

// RSVP list item for creator
public record RsvpListItemDto(
    Guid Id,
    string Name,
    string? Phone,
    string Attendance,
    int? GuestCount,
    string? Message,
    DateTime CreatedAt
);

// Summary stats for creator
public record RsvpSummaryDto(
    int Total,
    int Attending,
    int NotAttending,
    int Maybe,
    int TotalGuests
);
