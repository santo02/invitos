using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Undangan.Application.DTOs.Invitations;
using Undangan.Application.Interfaces;
using Undangan.Domain.Entities;
using Undangan.Domain.Enums;

namespace Undangan.Application.Services;

public class InvitationService : IInvitationService
{
    private readonly IAppDbContext _db;
    private readonly ILogger<InvitationService> _logger;

    public InvitationService(IAppDbContext db, ILogger<InvitationService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<InvitationDetailDto> CreateFromTemplateAsync(Guid userId, CreateInvitationRequest request)
    {
        // Get template with sections and theme
        var template = await _db.Templates
            .Include(t => t.Sections.OrderBy(s => s.Order))
            .Include(t => t.Theme)
            .Include(t => t.EventType)
            .FirstOrDefaultAsync(t => t.Id == request.TemplateId && t.IsActive);

        if (template == null)
            throw new InvalidOperationException("Template not found or inactive");

        // Generate slug if not provided
        var slug = string.IsNullOrWhiteSpace(request.Slug)
            ? GenerateSlug(request.Title)
            : request.Slug.ToLower().Replace(" ", "-");

        // Check slug uniqueness
        if (await _db.Invitations.AnyAsync(i => i.Slug == slug && !i.IsDeleted))
        {
            slug = $"{slug}-{Guid.NewGuid().ToString("N")[..6]}";
        }

        // Create invitation
        var invitation = new Invitation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TemplateId = template.Id,
            EventTypeId = template.EventTypeId,
            Title = request.Title,
            Slug = slug,
            Status = InvitationStatus.Draft,
            EventDataJson = "{}",
            ThemeOverrideJson = BuildThemeOverride(template.Theme),
            PreviewToken = Guid.NewGuid().ToString("N"),
            CreatedAt = DateTime.UtcNow
        };

        _db.Invitations.Add(invitation);

        // Copy template sections to invitation sections
        foreach (var templateSection in template.Sections)
        {
            var invitationSection = new InvitationSection
            {
                Id = Guid.NewGuid(),
                InvitationId = invitation.Id,
                SectionType = templateSection.SectionType,
                Order = templateSection.Order,
                IsEnabled = templateSection.IsEnabled,
                ContentJson = templateSection.DefaultContentJson,
                CreatedAt = DateTime.UtcNow
            };
            _db.InvitationSections.Add(invitationSection);
        }

        await _db.SaveChangesAsync();

        _logger.LogInformation("Created invitation {InvitationId} from template {TemplateId} by user {UserId}",
            invitation.Id, template.Id, userId);

        return await GetInvitationByIdAsync(userId, invitation.Id)
            ?? throw new InvalidOperationException("Failed to retrieve created invitation");
    }

    public async Task<List<InvitationListItemDto>> GetUserInvitationsAsync(Guid userId, string? status = null, int page = 1, int pageSize = 12)
    {
        var query = _db.Invitations
            .Where(i => i.UserId == userId && !i.IsDeleted)
            .Include(i => i.EventType)
            .Include(i => i.Template)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (Enum.TryParse<InvitationStatus>(status, true, out var statusEnum))
            {
                query = query.Where(i => i.Status == statusEnum);
            }
        }

        var invitations = await query
            .OrderByDescending(i => i.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(i => new InvitationListItemDto(
                i.Id,
                i.Title,
                i.Slug,
                i.Status.ToString(),
                i.EventType.Name,
                i.Template.Name,
                i.Template.PreviewImage,
                i.PreviewToken,
                i.CreatedAt,
                i.PublishedAt
            ))
            .ToListAsync();

        return invitations;
    }

    public async Task<InvitationDetailDto?> GetInvitationByIdAsync(Guid userId, Guid invitationId)
    {
        var invitation = await _db.Invitations
            .Include(i => i.EventType)
            .Include(i => i.Template)
            .Include(i => i.Sections.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted);

        if (invitation == null) return null;

        return MapToDetailDto(invitation);
    }

    public async Task<InvitationDetailDto?> GetInvitationBySlugAsync(string slug)
    {
        var invitation = await _db.Invitations
            .Include(i => i.EventType)
            .Include(i => i.Template)
            .Include(i => i.Sections.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(i => i.Slug == slug && !i.IsDeleted && i.Status == InvitationStatus.Published);

        if (invitation == null) return null;

        return MapToDetailDto(invitation);
    }

    public async Task<InvitationDetailDto?> GetInvitationByPreviewTokenAsync(string token)
    {
        var invitation = await _db.Invitations
            .Include(i => i.EventType)
            .Include(i => i.Template)
            .Include(i => i.Sections.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(i => i.PreviewToken == token && !i.IsDeleted);

        if (invitation == null) return null;

        return MapToDetailDto(invitation);
    }

    public async Task<InvitationDetailDto> UpdateInvitationAsync(Guid userId, Guid invitationId, UpdateInvitationRequest request)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Invitation not found");

        invitation.Title = request.Title;

        if (request.Slug != null)
        {
            var newSlug = request.Slug.ToLower().Replace(" ", "-");
            if (await _db.Invitations.AnyAsync(i => i.Slug == newSlug && i.Id != invitationId && !i.IsDeleted))
            {
                throw new InvalidOperationException("Slug already in use");
            }
            invitation.Slug = newSlug;
        }

        if (request.EventDataJson != null)
            invitation.EventDataJson = request.EventDataJson;

        if (request.ThemeOverrideJson != null)
            invitation.ThemeOverrideJson = request.ThemeOverrideJson;

        await _db.SaveChangesAsync();

        return await GetInvitationByIdAsync(userId, invitationId)
            ?? throw new InvalidOperationException("Failed to retrieve updated invitation");
    }

    public async Task DeleteInvitationAsync(Guid userId, Guid invitationId)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Invitation not found");

        invitation.IsDeleted = true;
        await _db.SaveChangesAsync();
    }

    public async Task<UserDashboardStatsDto> GetUserDashboardStatsAsync(Guid userId)
    {
        var invitations = await _db.Invitations
            .Where(i => i.UserId == userId && !i.IsDeleted)
            .Include(i => i.EventType)
            .Include(i => i.Template)
            .Include(i => i.RsvpResponses)
            .ToListAsync();

        var recentInvitations = invitations
            .OrderByDescending(i => i.CreatedAt)
            .Take(6)
            .Select(i => new InvitationListItemDto(
                i.Id,
                i.Title,
                i.Slug,
                i.Status.ToString(),
                i.EventType.Name,
                i.Template.Name,
                i.Template.PreviewImage,
                i.PreviewToken,
                i.CreatedAt,
                i.PublishedAt
            ))
            .ToList();

        return new UserDashboardStatsDto(
            TotalInvitations: invitations.Count,
            DraftCount: invitations.Count(i => i.Status == InvitationStatus.Draft),
            PublishedCount: invitations.Count(i => i.Status == InvitationStatus.Published),
            TotalViews: invitations.Sum(i => i.Template.ViewCount), // Approximation
            TotalRsvps: invitations.Sum(i => i.RsvpResponses.Count),
            RecentInvitations: recentInvitations
        );
    }

    public async Task<List<InvitationSectionDto>> GetSectionsAsync(Guid userId, Guid invitationId)
    {
        var invitation = await _db.Invitations
            .Include(i => i.Sections.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Invitation not found");

        return invitation.Sections.Select(MapSectionToDto).ToList();
    }

    public async Task<InvitationSectionDto> UpdateSectionAsync(Guid userId, Guid invitationId, Guid sectionId, UpdateSectionRequest request)
    {
        var section = await _db.InvitationSections
            .Include(s => s.Invitation)
            .FirstOrDefaultAsync(s => s.Id == sectionId && s.Invitation.UserId == userId && !s.Invitation.IsDeleted)
            ?? throw new InvalidOperationException("Section not found");

        if (request.IsEnabled.HasValue)
            section.IsEnabled = request.IsEnabled.Value;

        if (request.ContentJson != null)
            section.ContentJson = request.ContentJson;

        await _db.SaveChangesAsync();

        return new InvitationSectionDto(
            section.Id,
            section.SectionType.ToString(),
            section.Order,
            section.IsEnabled,
            section.ContentJson
        );
    }

    public async Task ReorderSectionsAsync(Guid userId, Guid invitationId, ReorderSectionsRequest request)
    {
        var invitation = await _db.Invitations
            .Include(i => i.Sections)
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Invitation not found");

        foreach (var item in request.Sections)
        {
            var section = invitation.Sections.FirstOrDefault(s => s.Id == item.SectionId);
            if (section != null)
            {
                section.Order = item.Order;
            }
        }

        await _db.SaveChangesAsync();
    }

    public async Task PublishInvitationAsync(Guid userId, Guid invitationId)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Invitation not found");

        invitation.Status = InvitationStatus.Published;
        invitation.PublishedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task UnpublishInvitationAsync(Guid userId, Guid invitationId)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.UserId == userId && !i.IsDeleted)
            ?? throw new InvalidOperationException("Invitation not found");

        invitation.Status = InvitationStatus.Unpublished;
        await _db.SaveChangesAsync();
    }

    // Helper methods
    private InvitationDetailDto MapToDetailDto(Invitation invitation)
    {
        return new InvitationDetailDto(
            invitation.Id,
            invitation.Title,
            invitation.Slug,
            invitation.Status.ToString(),
            invitation.EventTypeId,
            invitation.EventType.Name,
            invitation.TemplateId,
            invitation.Template.Name,
            invitation.Template.PreviewImage,
            invitation.EventDataJson,
            invitation.ThemeOverrideJson,
            invitation.PreviewToken,
            $"/{invitation.Slug}",
            invitation.CreatedAt,
            invitation.PublishedAt,
            invitation.Sections.Select(MapSectionToDto).ToList()
        );
    }

    private InvitationSectionDto MapSectionToDto(InvitationSection section)
    {
        return new InvitationSectionDto(
            section.Id,
            section.SectionType.ToString(),
            section.Order,
            section.IsEnabled,
            section.ContentJson
        );
    }

    private string BuildThemeOverride(Theme theme)
    {
        // ColorPaletteJson already contains the color palette as JSON
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            headingFont = theme.HeadingFont,
            bodyFont = theme.BodyFont,
            colorPalette = System.Text.Json.JsonSerializer.Deserialize<object>(theme.ColorPaletteJson)
        });
    }

    private string GenerateSlug(string title)
    {
        var slug = title.ToLower()
            .Replace(" ", "-")
            .Replace("'", "")
            .Replace("\"", "")
            .Replace("&", "dan")
            .Replace("@", "at");

        // Remove special characters
        slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[^a-z0-9\-]", "");

        // Add short random suffix
        return $"{slug}-{Guid.NewGuid().ToString("N")[..6]}";
    }
}
