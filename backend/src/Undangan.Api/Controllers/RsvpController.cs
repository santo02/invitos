using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Undangan.Application.DTOs.Rsvp;
using Undangan.Application.Interfaces;

namespace Undangan.Api.Controllers;

[ApiController]
public class RsvpController : ControllerBase
{
    private readonly IRsvpService _rsvpService;

    public RsvpController(IRsvpService rsvpService)
    {
        _rsvpService = rsvpService;
    }

    // POST /api/public/{slug}/rsvp - Public RSVP submission
    [AllowAnonymous]
    [EnableRateLimiting("PublicSubmit")]
    [HttpPost("api/public/{slug}/rsvp")]
    public async Task<IActionResult> Submit(string slug, [FromBody] SubmitRsvpRequest request)
    {
        try
        {
            await _rsvpService.SubmitRsvpAsync(slug, request);
            return Ok(new { success = true, message = "RSVP berhasil dikirim" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    // GET /api/invitations/{id}/rsvps - Creator RSVP list
    [Authorize]
    [HttpGet("api/invitations/{invitationId}/rsvps")]
    public async Task<IActionResult> GetRsvps(Guid invitationId, [FromQuery] string? attendance = null)
    {
        var userId = GetUserId();
        try
        {
            var rsvps = await _rsvpService.GetRsvpsAsync(userId, invitationId, attendance);
            return Ok(new { success = true, data = rsvps });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    // GET /api/invitations/{id}/rsvps/summary - Creator RSVP summary
    [Authorize]
    [HttpGet("api/invitations/{invitationId}/rsvps/summary")]
    public async Task<IActionResult> GetSummary(Guid invitationId)
    {
        var userId = GetUserId();
        try
        {
            var summary = await _rsvpService.GetSummaryAsync(userId, invitationId);
            return Ok(new { success = true, data = summary });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    // GET /api/invitations/{id}/rsvps/export - CSV export
    [Authorize]
    [HttpGet("api/invitations/{invitationId}/rsvps/export")]
    public async Task<IActionResult> ExportCsv(Guid invitationId)
    {
        var userId = GetUserId();
        try
        {
            var csv = await _rsvpService.ExportCsvAsync(userId, invitationId);
            return File(csv, "text/csv", $"rsvp-{invitationId}.csv");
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
