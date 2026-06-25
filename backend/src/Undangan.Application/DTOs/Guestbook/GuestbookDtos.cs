using System.ComponentModel.DataAnnotations;

namespace Undangan.Application.DTOs.Guestbook;

// Public guestbook submission
public record SubmitGuestbookRequest(
    [Required, StringLength(200)] string GuestName,
    [Required, StringLength(1000)] string Message
);

// Guestbook list item
public record GuestbookEntryDto(
    Guid Id,
    string GuestName,
    string Message,
    string Status,
    DateTime CreatedAt
);
