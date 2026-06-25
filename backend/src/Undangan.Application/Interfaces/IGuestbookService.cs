using Undangan.Application.DTOs.Guestbook;

namespace Undangan.Application.Interfaces;

public interface IGuestbookService
{
    Task SubmitEntryAsync(string slug, SubmitGuestbookRequest request);
    Task<List<GuestbookEntryDto>> GetEntriesAsync(Guid userId, Guid invitationId, string? status = null);
    Task DeleteEntryAsync(Guid userId, Guid invitationId, Guid entryId);
}
