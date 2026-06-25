using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text;
using Undangan.Application.DTOs.Rsvp;
using Undangan.Application.Interfaces;
using Undangan.Application.Utilities;
using Undangan.Domain.Entities;
using Undangan.Domain.Enums;

namespace Undangan.Application.Services;

public class RsvpService : IRsvpService
{
    private readonly IAppDbContext _db;
    private readonly ILogger<RsvpService> _logger;

    public RsvpService(IAppDbContext db, ILogger<RsvpService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task SubmitRsvpAsync(string slug, SubmitRsvpRequest request)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Slug == slug && !i.IsDeleted && i.Status == InvitationStatus.Published)
            ?? throw new InvalidOperationException("Undangan tidak ditemukan");

        // Parse attendance status
        if (!Enum.TryParse<AttendanceStatus>(request.Attendance, true, out var attendance))
        {
            throw new InvalidOperationException("Status kehadiran tidak valid");
        }

        var rsvp = new RsvpResponse
        {
            Id = Guid.NewGuid(),
            InvitationId = invitation.Id,
            Name = HtmlSanitizer.Sanitize(request.Name),
            Phone = HtmlSanitizer.Sanitize(request.Phone),
            Attendance = attendance,
            GuestCount = request.GuestCount,
            Message = HtmlSanitizer.Sanitize(request.Message),
            CreatedAt = DateTime.UtcNow
        };

        _db.RsvpResponses.Add(rsvp);
        await _db.SaveChangesAsync();

        _logger.LogInformation("RSVP submitted for invitation {Slug} by {Name}", slug, request.Name);
    }

    public async Task<List<RsvpListItemDto>> GetRsvpsAsync(Guid userId, Guid invitationId, string? attendance = null)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Undangan tidak ditemukan");

        var query = _db.RsvpResponses
            .Where(r => r.InvitationId == invitationId);

        if (!string.IsNullOrWhiteSpace(attendance) && Enum.TryParse<AttendanceStatus>(attendance, true, out var status))
        {
            query = query.Where(r => r.Attendance == status);
        }

        var results = await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new RsvpListItemDto(
                r.Id,
                r.Name,
                r.Phone,
                r.Attendance.ToString(),
                r.GuestCount,
                r.Message,
                r.CreatedAt
            ))
            .ToListAsync();

        return results;
    }

    public async Task<RsvpSummaryDto> GetSummaryAsync(Guid userId, Guid invitationId)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Undangan tidak ditemukan");

        var rsvps = await _db.RsvpResponses
            .Where(r => r.InvitationId == invitationId)
            .ToListAsync();

        return new RsvpSummaryDto(
            Total: rsvps.Count,
            Attending: rsvps.Count(r => r.Attendance == AttendanceStatus.Attending),
            NotAttending: rsvps.Count(r => r.Attendance == AttendanceStatus.NotAttending),
            Maybe: rsvps.Count(r => r.Attendance == AttendanceStatus.Maybe),
            TotalGuests: rsvps.Sum(r => (r.Attendance == AttendanceStatus.Attending ? (r.GuestCount ?? 1) : 0))
        );
    }

    public async Task<byte[]> ExportCsvAsync(Guid userId, Guid invitationId)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Undangan tidak ditemukan");

        var rsvps = await _db.RsvpResponses
            .Where(r => r.InvitationId == invitationId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Name,Phone,Attendance,GuestCount,Message,CreatedAt");
        foreach (var r in rsvps)
        {
            var name = EscapeCsv(r.Name);
            var phone = EscapeCsv(r.Phone ?? "");
            var message = EscapeCsv(r.Message ?? "");
            sb.AppendLine($"{name},{phone},{r.Attendance},{r.GuestCount ?? 1},{message},{r.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}
