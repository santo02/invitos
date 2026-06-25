using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Undangan.Application.DTOs.Invitations;
using Undangan.Application.Interfaces;

namespace Undangan.Api.Controllers;

[ApiController]
[Route("api/public")]
public class PublicController : ControllerBase
{
    private readonly IInvitationService _invitationService;
    private readonly IAppDbContext _db;

    public PublicController(IInvitationService invitationService, IAppDbContext db)
    {
        _invitationService = invitationService;
        _db = db;
    }

    // GET /api/public/{slug} - Public invitation page
    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var invitation = await _invitationService.GetInvitationBySlugAsync(slug);

        if (invitation == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Undangan tidak tersedia"
            });
        }

        var dto = new PublicInvitationDto(
            invitation.Id,
            invitation.Title,
            invitation.Slug,
            invitation.Status,
            invitation.EventTypeName,
            invitation.PreviewImage,
            invitation.EventDataJson,
            invitation.ThemeOverrideJson,
            $"/{invitation.Slug}",
            invitation.CreatedAt,
            invitation.PublishedAt,
            invitation.Sections
        );

        return Ok(new { success = true, data = dto });
    }

    // GET /api/public/{slug}/media - Public media files
    [HttpGet("{slug}/media")]
    public async Task<IActionResult> GetMedia(string slug)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Slug == slug && !i.IsDeleted && i.Status == Domain.Enums.InvitationStatus.Published);

        if (invitation == null)
        {
            return NotFound(new { success = false, message = "Undangan tidak tersedia" });
        }

        var media = await _db.MediaFiles
            .Where(m => m.InvitationId == invitation.Id)
            .OrderBy(m => m.FileType)
            .ThenBy(m => m.Order)
            .Select(m => new
            {
                id = m.Id,
                fileName = m.FileName,
                fileUrl = m.FileUrl,
                fileType = m.FileType,
                fileSize = m.FileSize,
                contentType = m.ContentType,
                order = m.Order,
                createdAt = m.CreatedAt
            })
            .ToListAsync();

        return Ok(new { success = true, data = media });
    }

    // GET /api/preview/{token} - Preview invitation by token (no auth required)
    [HttpGet("~/api/preview/{token}")]
    public async Task<IActionResult> GetByPreviewToken(string token)
    {
        var invitation = await _invitationService.GetInvitationByPreviewTokenAsync(token);

        if (invitation == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Undangan tidak ditemukan"
            });
        }

        var dto = new PublicInvitationDto(
            invitation.Id,
            invitation.Title,
            invitation.Slug,
            invitation.Status,
            invitation.EventTypeName,
            invitation.PreviewImage,
            invitation.EventDataJson,
            invitation.ThemeOverrideJson,
            $"/preview/{invitation.PreviewToken}",
            invitation.CreatedAt,
            invitation.PublishedAt,
            invitation.Sections
        );

        return Ok(new { success = true, data = dto });
    }

    // GET /api/preview/{token}/media - Preview media files
    [HttpGet("~/api/preview/{token}/media")]
    public async Task<IActionResult> GetPreviewMedia(string token)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.PreviewToken == token && !i.IsDeleted);

        if (invitation == null)
        {
            return NotFound(new { success = false, message = "Undangan tidak ditemukan" });
        }

        var media = await _db.MediaFiles
            .Where(m => m.InvitationId == invitation.Id)
            .OrderBy(m => m.FileType)
            .ThenBy(m => m.Order)
            .Select(m => new
            {
                id = m.Id,
                fileName = m.FileName,
                fileUrl = m.FileUrl,
                fileType = m.FileType,
                fileSize = m.FileSize,
                contentType = m.ContentType,
                order = m.Order,
                createdAt = m.CreatedAt
            })
            .ToListAsync();

        return Ok(new { success = true, data = media });
    }
}
