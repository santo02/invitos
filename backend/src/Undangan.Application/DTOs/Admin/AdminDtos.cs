using System.ComponentModel.DataAnnotations;
using Undangan.Domain.Enums;

namespace Undangan.Application.DTOs.Admin;

// ============ EventType ============
public record EventTypeDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    string? IconName,
    bool IsActive,
    int TemplateCount,
    DateTime CreatedAt
);

public record CreateEventTypeRequest(
    [Required, StringLength(100)] string Name,
    [Required, StringLength(100)] string Slug,
    [StringLength(500)] string? Description,
    [StringLength(50)] string? IconName
);

public record UpdateEventTypeRequest(
    [Required, StringLength(100)] string Name,
    [Required, StringLength(100)] string Slug,
    [StringLength(500)] string? Description,
    [StringLength(50)] string? IconName,
    bool IsActive
);

// ============ Theme ============
public record ThemeDto(
    Guid Id,
    string Name,
    string HeadingFont,
    string BodyFont,
    ColorPaletteDto ColorPalette,
    string? PreviewImage,
    DateTime CreatedAt
);

public record ColorPaletteDto(
    string Primary,
    string Secondary,
    string Accent,
    string Background,
    string Text
);

public record CreateThemeRequest(
    [Required, StringLength(100)] string Name,
    [Required, StringLength(100)] string HeadingFont,
    [Required, StringLength(100)] string BodyFont,
    [Required] ColorPaletteDto ColorPalette,
    string? PreviewImage
);

public record UpdateThemeRequest(
    [Required, StringLength(100)] string Name,
    [Required, StringLength(100)] string HeadingFont,
    [Required, StringLength(100)] string BodyFont,
    [Required] ColorPaletteDto ColorPalette,
    string? PreviewImage
);

// ============ Template ============
public record TemplateDto(
    Guid Id,
    string Name,
    string? Description,
    Guid EventTypeId,
    string EventTypeName,
    Guid ThemeId,
    string ThemeName,
    string? PreviewImage,
    bool IsActive,
    string PricingType,
    int ViewCount,
    int SectionCount,
    DateTime CreatedAt
);

public record CreateTemplateRequest(
    [Required, StringLength(200)] string Name,
    [StringLength(500)] string? Description,
    [Required] Guid EventTypeId,
    [Required] Guid ThemeId,
    string? PreviewImage,
    string PricingType
);

public record UpdateTemplateRequest(
    [Required, StringLength(200)] string Name,
    [StringLength(500)] string? Description,
    [Required] Guid EventTypeId,
    [Required] Guid ThemeId,
    string? PreviewImage,
    bool IsActive,
    string PricingType
);

// ============ TemplateSection ============
public record TemplateSectionDto(
    Guid Id,
    Guid TemplateId,
    SectionType SectionType,
    int Order,
    bool IsEnabled,
    string DefaultContentJson
);

public record UpdateSectionsRequest(
    [Required] List<SectionUpdateDto> Sections
);

public record SectionUpdateDto(
    [Required] Guid Id,
    int Order,
    bool IsEnabled,
    string DefaultContentJson
);

// ============ Template Preview ============
public record TemplatePreviewDto(
    TemplateDto Template,
    List<TemplateSectionDto> Sections,
    ThemeDto Theme
);

// ============ Paginated Result ============
public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);
