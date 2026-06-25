using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Undangan.Application.DTOs.Guestbook;
using Undangan.Application.Interfaces;
using Undangan.Domain.Enums;

namespace Undangan.Api.Controllers;

[ApiController]
public class GuestbookController : ControllerBase
{
    private readonly IGuestbookService _guestbookService;
    private readonly IAppDbContext _db;

    public GuestbookController(IGuestbookService guestbookService, IAppDbContext db)
    {
        _guestbookService = guestbookService;
        _db = db;
    }

    // POST /api/public/{slug}/guestbook - Public guestbook submission
    [AllowAnonymous]
    [EnableRateLimiting("PublicSubmit")]
    [HttpPost("api/public/{slug}/guestbook")]
    public async Task<IActionResult> Submit(string slug, [FromBody] SubmitGuestbookRequest request)
    {
        try
        {
            await _guestbookService.SubmitEntryAsync(slug, request);
            return Ok(new { success = true, message = "Pesan berhasil dikirim" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    // GET /api/public/{slug}/guestbook - Public guestbook entries (approved only)
    [AllowAnonymous]
    [HttpGet("api/public/{slug}/guestbook")]
    public async Task<IActionResult> GetPublicEntries(string slug)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Slug == slug && !i.IsDeleted && i.Status == InvitationStatus.Published);

        if (invitation == null)
            return NotFound(new { success = false, message = "Undangan tidak ditemukan" });

        var entries = await _db.GuestbookEntries
            .Where(e => e.InvitationId == invitation.Id && e.Status == GuestbookEntryStatus.Approved)
            .OrderByDescending(e => e.CreatedAt)
            .Take(20)
            .Select(e => new GuestbookEntryDto(
                e.Id,
                e.GuestName,
                e.Message,
                e.Status.ToString(),
                e.CreatedAt
            ))
            .ToListAsync();

        return Ok(new { success = true, data = entries });
    }

    // GET /api/invitations/{id}/guestbook - Creator list
    [Authorize]
    [HttpGet("api/invitations/{invitationId}/guestbook")]
    public async Task<IActionResult> GetEntries(Guid invitationId, [FromQuery] string? status = null)
    {
        var userId = GetUserId();
        try
        {
            var entries = await _guestbookService.GetEntriesAsync(userId, invitationId, status);
            return Ok(new { success = true, data = entries });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    // DELETE /api/invitations/{id}/guestbook/{entryId} - Creator delete
    [Authorize]
    [HttpDelete("api/invitations/{invitationId}/guestbook/{entryId}")]
    public async Task<IActionResult> DeleteEntry(Guid invitationId, Guid entryId)
    {
        var userId = GetUserId();
        try
        {
            await _guestbookService.DeleteEntryAsync(userId, invitationId, entryId);
            return Ok(new { success = true, message = "Pesan berhasil dihapus" });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(claim!);
    }
}
