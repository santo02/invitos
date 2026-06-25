using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Undangan.Application.DTOs.Guestbook;
using Undangan.Application.Interfaces;
using Undangan.Application.Utilities;
using Undangan.Domain.Entities;
using Undangan.Domain.Enums;

namespace Undangan.Application.Services;

public class GuestbookService : IGuestbookService
{
    private readonly IAppDbContext _db;
    private readonly ILogger<GuestbookService> _logger;

    public GuestbookService(IAppDbContext db, ILogger<GuestbookService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task SubmitEntryAsync(string slug, SubmitGuestbookRequest request)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Slug == slug && !i.IsDeleted && i.Status == InvitationStatus.Published)
            ?? throw new InvalidOperationException("Undangan tidak ditemukan");

        var entry = new GuestbookEntry
        {
            Id = Guid.NewGuid(),
            InvitationId = invitation.Id,
            GuestName = HtmlSanitizer.Sanitize(request.GuestName),
            Message = HtmlSanitizer.Sanitize(request.Message),
            Status = GuestbookEntryStatus.Approved, // Auto-approve for MVP
            CreatedAt = DateTime.UtcNow
        };

        _db.GuestbookEntries.Add(entry);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Guestbook entry added for invitation {Slug} by {Name}", slug, request.GuestName);
    }

    public async Task<List<GuestbookEntryDto>> GetEntriesAsync(Guid userId, Guid invitationId, string? status = null)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Undangan tidak ditemukan");

        var query = _db.GuestbookEntries
            .Where(e => e.InvitationId == invitationId);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<GuestbookEntryStatus>(status, true, out var entryStatus))
        {
            query = query.Where(e => e.Status == entryStatus);
        }

        var results = await query
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new GuestbookEntryDto(
                e.Id,
                e.GuestName,
                e.Message,
                e.Status.ToString(),
                e.CreatedAt
            ))
            .ToListAsync();

        return results;
    }

    public async Task DeleteEntryAsync(Guid userId, Guid invitationId, Guid entryId)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Undangan tidak ditemukan");

        var entry = await _db.GuestbookEntries
            .FirstOrDefaultAsync(e => e.Id == entryId && e.InvitationId == invitationId)
            ?? throw new InvalidOperationException("Entri tidak ditemukan");

        _db.GuestbookEntries.Remove(entry);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Guestbook entry {EntryId} deleted for invitation {InvitationId}", entryId, invitationId);
    }
}
