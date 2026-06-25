using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Undangan.Application.Interfaces;

namespace Undangan.Api.Controllers;

[ApiController]
[Route("api/invitations/{invitationId}/media")]
[Authorize]
public class MediaController : ControllerBase
{
    private readonly IAppDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<MediaController> _logger;

    private static readonly long MaxFileSize = 5 * 1024 * 1024; // 5MB
    private static readonly string[] AllowedTypes = { "image/jpeg", "image/png", "image/webp", "image/gif" };

    public MediaController(IAppDbContext db, IWebHostEnvironment env, ILogger<MediaController> logger)
    {
        _db = db;
        _env = env;
        _logger = logger;
    }

    // POST /api/invitations/{id}/media/upload
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10 * 1024 * 1024)] // 10MB total request
    public async Task<IActionResult> Upload(Guid invitationId, IFormFile file, [FromForm] string fileType = "gallery")
    {
        var userId = GetUserId();

        // Verify invitation ownership
        var invitation = await _db.Invitations.FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted);
        if (invitation == null)
            return NotFound(new { success = false, message = "Invitation not found" });

        // Validate file
        if (file == null || file.Length == 0)
            return BadRequest(new { success = false, message = "No file provided" });

        if (file.Length > MaxFileSize)
            return BadRequest(new { success = false, message = "File size exceeds 5MB limit" });

        if (!AllowedTypes.Contains(file.ContentType.ToLower()))
            return BadRequest(new { success = false, message = "Only JPG, PNG, WebP, and GIF files are allowed" });

        // Create uploads directory
        var uploadsDir = Path.Combine(_env.ContentRootPath, "uploads", invitationId.ToString());
        Directory.CreateDirectory(uploadsDir);

        // Generate unique filename
        var ext = Path.GetExtension(file.FileName).ToLower();
        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadsDir, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Determine order
        var existingCount = await _db.MediaFiles.CountAsync(m => m.InvitationId == invitationId && m.FileType == fileType);

        // Save metadata
        var mediaFile = new Domain.Entities.MediaFile
        {
            Id = Guid.NewGuid(),
            InvitationId = invitationId,
            FileName = file.FileName,
            FileUrl = $"/uploads/{invitationId}/{fileName}",
            FileType = fileType, // cover or gallery
            FileSize = file.Length,
            ContentType = file.ContentType,
            Order = fileType == "cover" ? 0 : existingCount,
            CreatedAt = DateTime.UtcNow
        };

        _db.MediaFiles.Add(mediaFile);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Uploaded media {MediaId} for invitation {InvitationId}", mediaFile.Id, invitationId);

        return Ok(new
        {
            success = true,
            data = new
            {
                id = mediaFile.Id,
                fileName = mediaFile.FileName,
                fileUrl = mediaFile.FileUrl,
                fileType = mediaFile.FileType,
                fileSize = mediaFile.FileSize,
                contentType = mediaFile.ContentType,
                order = mediaFile.Order,
                createdAt = mediaFile.CreatedAt
            }
        });
    }

    // GET /api/invitations/{id}/media
    [HttpGet]
    public async Task<IActionResult> ListMedia(Guid invitationId)
    {
        var userId = GetUserId();

        var invitation = await _db.Invitations.FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted);
        if (invitation == null)
            return NotFound(new { success = false, message = "Invitation not found" });

        var media = await _db.MediaFiles
            .Where(m => m.InvitationId == invitationId)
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

    // DELETE /api/invitations/{id}/media/{mediaId}
    [HttpDelete("{mediaId}")]
    public async Task<IActionResult> DeleteMedia(Guid invitationId, Guid mediaId)
    {
        var userId = GetUserId();

        var media = await _db.MediaFiles
            .Include(m => m.Invitation)
            .FirstOrDefaultAsync(m => m.Id == mediaId && m.Invitation.UserId == userId && !m.Invitation.IsDeleted);

        if (media == null)
            return NotFound(new { success = false, message = "Media not found" });

        // Delete physical file
        var filePath = Path.Combine(_env.ContentRootPath, media.FileUrl.TrimStart('/'));
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }

        _db.MediaFiles.Remove(media);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Deleted media {MediaId}", mediaId);

        return Ok(new { success = true, message = "Media deleted" });
    }

    // PUT /api/invitations/{id}/media/reorder
    [HttpPut("reorder")]
    public async Task<IActionResult> ReorderMedia(Guid invitationId, [FromBody] ReorderRequest request)
    {
        var userId = GetUserId();

        var invitation = await _db.Invitations.FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted);
        if (invitation == null)
            return NotFound(new { success = false, message = "Invitation not found" });

        var mediaFiles = await _db.MediaFiles
            .Where(m => m.InvitationId == invitationId)
            .ToListAsync();

        foreach (var item in request.Items)
        {
            var media = mediaFiles.FirstOrDefault(m => m.Id == item.Id);
            if (media != null)
            {
                media.Order = item.Order;
            }
        }

        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = "Media reordered" });
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Invalid user");
        return userId;
    }
}

public record ReorderRequest(List<ReorderItem> Items);
public record ReorderItem(Guid Id, int Order);
