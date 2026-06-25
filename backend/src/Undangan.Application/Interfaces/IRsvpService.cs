using Undangan.Application.DTOs.Rsvp;

namespace Undangan.Application.Interfaces;

public interface IRsvpService
{
    Task SubmitRsvpAsync(string slug, SubmitRsvpRequest request);
    Task<List<RsvpListItemDto>> GetRsvpsAsync(Guid userId, Guid invitationId, string? attendance = null);
    Task<RsvpSummaryDto> GetSummaryAsync(Guid userId, Guid invitationId);
    Task<byte[]> ExportCsvAsync(Guid userId, Guid invitationId);
}
