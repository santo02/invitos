using System.ComponentModel.DataAnnotations;

namespace Undangan.Application.DTOs.Invitations;

// DTO for creating invitation from template
public record CreateInvitationRequest(
    [Required] Guid TemplateId,
    [Required, StringLength(200)] string Title,
    [StringLength(100)] string? Slug
);

// DTO for invitation list item
public record InvitationListItemDto(
    Guid Id,
    string Title,
    string? Slug,
    string Status,
    string EventTypeName,
    string TemplateName,
    string? PreviewImage,
    string PreviewToken,
    DateTime CreatedAt,
    DateTime? PublishedAt
);

// DTO for invitation detail (used in editor)
public record InvitationDetailDto(
    Guid Id,
    string Title,
    string? Slug,
    string Status,
    Guid EventTypeId,
    string EventTypeName,
    Guid TemplateId,
    string TemplateName,
    string? PreviewImage,
    string EventDataJson,
    string ThemeOverrideJson,
    string PreviewToken,
    string PublicUrl,
    DateTime CreatedAt,
    DateTime? PublishedAt,
    List<InvitationSectionDto> Sections
);

public record InvitationSectionDto(
    Guid Id,
    string SectionType,
    int Order,
    bool IsEnabled,
    string ContentJson
);

public record UpdateInvitationRequest(
    [Required, StringLength(200)] string Title,
    [StringLength(100)] string? Slug,
    string? EventDataJson,
    string? ThemeOverrideJson
);

public record UpdateSectionRequest(
    bool? IsEnabled,
    string? ContentJson
);

public record ReorderSectionsRequest(
    List<SectionOrderDto> Sections
);

public record SectionOrderDto(
    Guid SectionId,
    int Order
);

// Stats for user dashboard
public record UserDashboardStatsDto(
    int TotalInvitations,
    int DraftCount,
    int PublishedCount,
    int TotalViews,
    int TotalRsvps,
    List<InvitationListItemDto> RecentInvitations
);

// Public invitation DTO (no internal data leaked)
public record PublicInvitationDto(
    Guid Id,
    string Title,
    string Slug,
    string Status,
    string EventTypeName,
    string? PreviewImage,
    string EventDataJson,
    string ThemeOverrideJson,
    string PublicUrl,
    DateTime CreatedAt,
    DateTime? PublishedAt,
    List<InvitationSectionDto> Sections
);
