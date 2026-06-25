using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Undangan.Application.DTOs.Invitations;
using Undangan.Application.Interfaces;

namespace Undangan.Api.Controllers;

[ApiController]
[Route("api/invitations")]
[Authorize]
public class InvitationsController : ControllerBase
{
    private readonly IInvitationService _invitationService;

    public InvitationsController(IInvitationService invitationService)
    {
        _invitationService = invitationService;
    }

    // GET /api/invitations/dashboard - User dashboard stats
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var userId = GetUserId();
        var stats = await _invitationService.GetUserDashboardStatsAsync(userId);
        return Ok(new { success = true, data = stats });
    }

    // GET /api/invitations - List user's invitations
    [HttpGet]
    public async Task<IActionResult> ListInvitations([FromQuery] string? status = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
    {
        var userId = GetUserId();
        var invitations = await _invitationService.GetUserInvitationsAsync(userId, status, page, pageSize);
        return Ok(new { success = true, data = invitations });
    }

    // POST /api/invitations - Create invitation from template
    [HttpPost]
    public async Task<IActionResult> CreateInvitation([FromBody] CreateInvitationRequest request)
    {
        var userId = GetUserId();
        try
        {
            var invitation = await _invitationService.CreateFromTemplateAsync(userId, request);
            return CreatedAtAction(nameof(GetInvitation), new { id = invitation.Id }, new { success = true, data = invitation });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    // GET /api/invitations/{id} - Get invitation details
    [HttpGet("{id}")]
    public async Task<IActionResult> GetInvitation(Guid id)
    {
        var userId = GetUserId();
        var invitation = await _invitationService.GetInvitationByIdAsync(userId, id);
        if (invitation == null)
            return NotFound(new { success = false, message = "Invitation not found" });

        return Ok(new { success = true, data = invitation });
    }

    // PUT /api/invitations/{id} - Update invitation
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInvitation(Guid id, [FromBody] UpdateInvitationRequest request)
    {
        var userId = GetUserId();
        try
        {
            var invitation = await _invitationService.UpdateInvitationAsync(userId, id, request);
            return Ok(new { success = true, data = invitation });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    // DELETE /api/invitations/{id} - Soft delete invitation
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInvitation(Guid id)
    {
        var userId = GetUserId();
        try
        {
            await _invitationService.DeleteInvitationAsync(userId, id);
            return Ok(new { success = true, message = "Invitation deleted" });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    // POST /api/invitations/{id}/publish - Publish invitation
    [HttpPost("{id}/publish")]
    public async Task<IActionResult> PublishInvitation(Guid id)
    {
        var userId = GetUserId();
        try
        {
            await _invitationService.PublishInvitationAsync(userId, id);
            return Ok(new { success = true, message = "Invitation published" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    // POST /api/invitations/{id}/unpublish - Unpublish invitation
    [HttpPost("{id}/unpublish")]
    public async Task<IActionResult> UnpublishInvitation(Guid id)
    {
        var userId = GetUserId();
        try
        {
            await _invitationService.UnpublishInvitationAsync(userId, id);
            return Ok(new { success = true, message = "Invitation unpublished" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    // GET /api/invitations/{id}/slug/check - Check slug availability
    [HttpGet("{id}/slug/check")]
    public async Task<IActionResult> CheckSlug(Guid id, [FromQuery] string slug)
    {
        var userId = GetUserId();

        // Validate slug format
        if (string.IsNullOrWhiteSpace(slug) || slug.Length < 3 || slug.Length > 50)
        {
            return Ok(new
            {
                success = true,
                data = new
                {
                    available = false,
                    message = "Slug harus 3-50 karakter"
                }
            });
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(slug, @"^[a-z0-9-]+$"))
        {
            return Ok(new
            {
                success = true,
                data = new
                {
                    available = false,
                    message = "Slug hanya boleh berisi huruf kecil, angka, dan tanda hubung"
                }
            });
        }

        // Check uniqueness (exclude current invitation)
        var db = HttpContext.RequestServices.GetRequiredService<IAppDbContext>();
        var exists = await db.Invitations.AnyAsync(i => i.Slug == slug && i.Id != id && !i.IsDeleted);

        if (exists)
        {
            return Ok(new
            {
                success = true,
                data = new
                {
                    available = false,
                    message = "Slug sudah digunakan"
                }
            });
        }

        return Ok(new
        {
            success = true,
            data = new
            {
                available = true,
                message = "Slug tersedia"
            }
        });
    }

    // GET /api/invitations/{id}/sections - Get invitation sections
    [HttpGet("{id}/sections")]
    public async Task<IActionResult> GetSections(Guid id)
    {
        var userId = GetUserId();
        try
        {
            var sections = await _invitationService.GetSectionsAsync(userId, id);
            return Ok(new { success = true, data = sections });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    // PUT /api/invitations/{id}/sections/{sectionId} - Update section
    [HttpPut("{id}/sections/{sectionId}")]
    public async Task<IActionResult> UpdateSection(Guid id, Guid sectionId, [FromBody] UpdateSectionRequest request)
    {
        var userId = GetUserId();
        try
        {
            var section = await _invitationService.UpdateSectionAsync(userId, id, sectionId, request);
            return Ok(new { success = true, data = section });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    // PUT /api/invitations/{id}/sections/reorder - Reorder sections
    [HttpPut("{id}/sections/reorder")]
    public async Task<IActionResult> ReorderSections(Guid id, [FromBody] ReorderSectionsRequest request)
    {
        var userId = GetUserId();
        try
        {
            await _invitationService.ReorderSectionsAsync(userId, id, request);
            return Ok(new { success = true, message = "Sections reordered" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user");
        }
        return userId;
    }
}
