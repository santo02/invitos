using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Undangan.Application.DTOs.Admin;
using Undangan.Application.Interfaces;
using Undangan.Domain.Entities;
using Undangan.Domain.Enums;

namespace Undangan.Application.Services;

public class AdminService : IAdminService
{
    private readonly IAppDbContext _db;
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AdminService(IAppDbContext db)
    {
        _db = db;
    }

    // ==================== EventType ====================

    public async Task<PagedResult<EventTypeDto>> GetEventTypesAsync(int page = 1, int pageSize = 50)
    {
        var query = _db.EventTypes.AsQueryable();
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(e => e.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EventTypeDto(
                e.Id, e.Name, e.Slug, e.Description, e.IconName,
                e.IsActive, e.Templates.Count, e.CreatedAt
            ))
            .ToListAsync();

        return new PagedResult<EventTypeDto>(items, totalCount, page, pageSize);
    }

    public async Task<EventTypeDto?> GetEventTypeByIdAsync(Guid id)
    {
        return await _db.EventTypes
            .Where(e => e.Id == id)
            .Select(e => new EventTypeDto(
                e.Id, e.Name, e.Slug, e.Description, e.IconName,
                e.IsActive, e.Templates.Count, e.CreatedAt
            ))
            .FirstOrDefaultAsync();
    }

    public async Task<EventTypeDto> CreateEventTypeAsync(CreateEventTypeRequest request)
    {
        var entity = new EventType
        {
            Name = request.Name,
            Slug = request.Slug,
            Description = request.Description,
            IconName = request.IconName,
            IsActive = true
        };

        _db.EventTypes.Add(entity);
        await _db.SaveChangesAsync();

        return new EventTypeDto(entity.Id, entity.Name, entity.Slug, entity.Description,
            entity.IconName, entity.IsActive, 0, entity.CreatedAt);
    }

    public async Task<EventTypeDto?> UpdateEventTypeAsync(Guid id, UpdateEventTypeRequest request)
    {
        var entity = await _db.EventTypes.FindAsync(id);
        if (entity is null) return null;

        entity.Name = request.Name;
        entity.Slug = request.Slug;
        entity.Description = request.Description;
        entity.IconName = request.IconName;
        entity.IsActive = request.IsActive;

        await _db.SaveChangesAsync();

        var templateCount = await _db.Templates.CountAsync(t => t.EventTypeId == id);
        return new EventTypeDto(entity.Id, entity.Name, entity.Slug, entity.Description,
            entity.IconName, entity.IsActive, templateCount, entity.CreatedAt);
    }

    public async Task<bool> DeleteEventTypeAsync(Guid id)
    {
        var entity = await _db.EventTypes.FindAsync(id);
        if (entity is null) return false;

        var hasTemplates = await _db.Templates.AnyAsync(t => t.EventTypeId == id);
        if (hasTemplates) return false; // Don't delete if templates exist

        _db.EventTypes.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    // ==================== Theme ====================

    public async Task<PagedResult<ThemeDto>> GetThemesAsync(int page = 1, int pageSize = 50)
    {
        var query = _db.Themes.AsQueryable();
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<ThemeDto>(
            items.Select(MapThemeToDto).ToList(),
            totalCount, page, pageSize
        );
    }

    public async Task<ThemeDto?> GetThemeByIdAsync(Guid id)
    {
        var theme = await _db.Themes.FindAsync(id);
        return theme is null ? null : MapThemeToDto(theme);
    }

    public async Task<ThemeDto> CreateThemeAsync(CreateThemeRequest request)
    {
        var entity = new Theme
        {
            Name = request.Name,
            HeadingFont = request.HeadingFont,
            BodyFont = request.BodyFont,
            ColorPaletteJson = JsonSerializer.Serialize(request.ColorPalette, JsonOpts),
            PreviewImage = request.PreviewImage
        };

        _db.Themes.Add(entity);
        await _db.SaveChangesAsync();
        return MapThemeToDto(entity);
    }

    public async Task<ThemeDto?> UpdateThemeAsync(Guid id, UpdateThemeRequest request)
    {
        var entity = await _db.Themes.FindAsync(id);
        if (entity is null) return null;

        entity.Name = request.Name;
        entity.HeadingFont = request.HeadingFont;
        entity.BodyFont = request.BodyFont;
        entity.ColorPaletteJson = JsonSerializer.Serialize(request.ColorPalette, JsonOpts);
        entity.PreviewImage = request.PreviewImage;

        await _db.SaveChangesAsync();
        return MapThemeToDto(entity);
    }

    public async Task<bool> DeleteThemeAsync(Guid id)
    {
        var entity = await _db.Themes.FindAsync(id);
        if (entity is null) return false;

        var hasTemplates = await _db.Templates.AnyAsync(t => t.ThemeId == id);
        if (hasTemplates) return false;

        _db.Themes.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    // ==================== Template ====================

    public async Task<PagedResult<TemplateDto>> GetTemplatesAsync(int page = 1, int pageSize = 20, Guid? eventTypeId = null)
    {
        var query = _db.Templates
            .Include(t => t.EventType)
            .Include(t => t.Theme)
            .AsQueryable();

        if (eventTypeId.HasValue)
            query = query.Where(t => t.EventTypeId == eventTypeId.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = items.Select(t => new TemplateDto(
            t.Id, t.Name, t.Description, t.EventTypeId, t.EventType.Name,
            t.ThemeId, t.Theme.Name, t.PreviewImage, t.IsActive,
            t.PricingType, t.ViewCount, t.Sections.Count, t.CreatedAt
        )).ToList();

        return new PagedResult<TemplateDto>(dtos, totalCount, page, pageSize);
    }

    public async Task<TemplateDto?> GetTemplateByIdAsync(Guid id)
    {
        var template = await _db.Templates
            .Include(t => t.EventType)
            .Include(t => t.Theme)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (template is null) return null;

        return new TemplateDto(
            template.Id, template.Name, template.Description,
            template.EventTypeId, template.EventType.Name,
            template.ThemeId, template.Theme.Name, template.PreviewImage,
            template.IsActive, template.PricingType, template.ViewCount,
            template.Sections.Count, template.CreatedAt
        );
    }

    public async Task<TemplatePreviewDto?> GetTemplatePreviewAsync(Guid id)
    {
        var template = await _db.Templates
            .Include(t => t.EventType)
            .Include(t => t.Theme)
            .Include(t => t.Sections.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(t => t.Id == id);

        if (template is null) return null;

        var templateDto = new TemplateDto(
            template.Id, template.Name, template.Description,
            template.EventTypeId, template.EventType.Name,
            template.ThemeId, template.Theme.Name, template.PreviewImage,
            template.IsActive, template.PricingType, template.ViewCount,
            template.Sections.Count, template.CreatedAt
        );

        var sections = template.Sections.Select(s => new TemplateSectionDto(
            s.Id, s.TemplateId, s.SectionType, s.Order, s.IsEnabled, s.DefaultContentJson
        )).ToList();

        var themeDto = MapThemeToDto(template.Theme);

        return new TemplatePreviewDto(templateDto, sections, themeDto);
    }

    public async Task<TemplateDto> CreateTemplateAsync(CreateTemplateRequest request)
    {
        var template = new Template
        {
            Name = request.Name,
            Description = request.Description,
            EventTypeId = request.EventTypeId,
            ThemeId = request.ThemeId,
            PreviewImage = request.PreviewImage,
            PricingType = request.PricingType ?? "free",
            IsActive = true
        };

        _db.Templates.Add(template);
        await _db.SaveChangesAsync();

        // Auto-create default sections based on event type
        var defaultSections = GetDefaultSections(request.EventTypeId);
        var order = 0;
        foreach (var sectionType in defaultSections)
        {
            var section = new TemplateSection
            {
                TemplateId = template.Id,
                SectionType = sectionType,
                Order = order++,
                IsEnabled = true,
                DefaultContentJson = GetDefaultContent(sectionType)
            };
            _db.TemplateSections.Add(section);
        }
        await _db.SaveChangesAsync();

        var eventType = await _db.EventTypes.FindAsync(request.EventTypeId);
        var theme = await _db.Themes.FindAsync(request.ThemeId);

        return new TemplateDto(
            template.Id, template.Name, template.Description,
            template.EventTypeId, eventType?.Name ?? "",
            template.ThemeId, theme?.Name ?? "", template.PreviewImage,
            template.IsActive, template.PricingType, template.ViewCount,
            defaultSections.Length, template.CreatedAt
        );
    }

    public async Task<TemplateDto?> UpdateTemplateAsync(Guid id, UpdateTemplateRequest request)
    {
        var template = await _db.Templates
            .Include(t => t.EventType)
            .Include(t => t.Theme)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (template is null) return null;

        template.Name = request.Name;
        template.Description = request.Description;
        template.EventTypeId = request.EventTypeId;
        template.ThemeId = request.ThemeId;
        template.PreviewImage = request.PreviewImage;
        template.IsActive = request.IsActive;
        template.PricingType = request.PricingType;

        await _db.SaveChangesAsync();

        var sectionCount = await _db.TemplateSections.CountAsync(s => s.TemplateId == id);
        var eventType = await _db.EventTypes.FindAsync(request.EventTypeId);
        var theme = await _db.Themes.FindAsync(request.ThemeId);

        return new TemplateDto(
            template.Id, template.Name, template.Description,
            template.EventTypeId, eventType?.Name ?? "",
            template.ThemeId, theme?.Name ?? "", template.PreviewImage,
            template.IsActive, template.PricingType, template.ViewCount,
            sectionCount, template.CreatedAt
        );
    }

    public async Task<bool> DeleteTemplateAsync(Guid id)
    {
        var template = await _db.Templates.FindAsync(id);
        if (template is null) return false;

        // Remove sections first
        var sections = await _db.TemplateSections.Where(s => s.TemplateId == id).ToListAsync();
        _db.TemplateSections.RemoveRange(sections);
        _db.Templates.Remove(template);
        await _db.SaveChangesAsync();
        return true;
    }

    // ==================== Template Sections ====================

    public async Task<List<TemplateSectionDto>> GetTemplateSectionsAsync(Guid templateId)
    {
        return await _db.TemplateSections
            .Where(s => s.TemplateId == templateId)
            .OrderBy(s => s.Order)
            .Select(s => new TemplateSectionDto(
                s.Id, s.TemplateId, s.SectionType, s.Order, s.IsEnabled, s.DefaultContentJson
            ))
            .ToListAsync();
    }

    public async Task<bool> UpdateTemplateSectionsAsync(Guid templateId, UpdateSectionsRequest request)
    {
        var template = await _db.Templates.FindAsync(templateId);
        if (template is null) return false;

        foreach (var update in request.Sections)
        {
            var section = await _db.TemplateSections.FindAsync(update.Id);
            if (section is null || section.TemplateId != templateId) continue;

            section.Order = update.Order;
            section.IsEnabled = update.IsEnabled;
            section.DefaultContentJson = update.DefaultContentJson;
        }

        await _db.SaveChangesAsync();
        return true;
    }

    // ==================== Helpers ====================

    private static ThemeDto MapThemeToDto(Theme theme)
    {
        var palette = JsonSerializer.Deserialize<ColorPaletteDto>(theme.ColorPaletteJson, JsonOpts)
            ?? new ColorPaletteDto("#6366f1", "#ec4899", "#f59e0b", "#ffffff", "#1f2937");

        return new ThemeDto(theme.Id, theme.Name, theme.HeadingFont, theme.BodyFont,
            palette, theme.PreviewImage, theme.CreatedAt);
    }

    private static SectionType[] GetDefaultSections(Guid eventTypeId)
    {
        // Wedding: all 8 sections; Birthday: 6 sections (no Couple)
        // For now return all sections; real logic would check event type
        return new[]
        {
            SectionType.Cover,
            SectionType.Couple,
            SectionType.EventDetails,
            SectionType.Location,
            SectionType.Countdown,
            SectionType.Gallery,
            SectionType.Rsvp,
            SectionType.GuestbookClosing
        };
    }

    private static string GetDefaultContent(SectionType sectionType)
    {
        return sectionType switch
        {
            SectionType.Cover => """{"title":"Your Event Title","subtitle":"We invite you to celebrate"}""",
            SectionType.Couple => """{"person1Name":"Name 1","person2Name":"Name 2","person1Bio":"","person2Bio":""}""",
            SectionType.EventDetails => """{"date":"","time":"","description":"","dressCode":""}""",
            SectionType.Location => """{"venueName":"","address":"","mapLink":""}""",
            SectionType.Countdown => """{"eventDate":""}""",
            SectionType.Gallery => """{"images":[]}""",
            SectionType.Rsvp => """{"enabled":true}""",
            SectionType.GuestbookClosing => """{"message":"Thank you for your wishes!"}""",
            _ => "{}"
        };
    }
}
