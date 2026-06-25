using Undangan.Application.DTOs.Admin;

namespace Undangan.Application.Interfaces;

public interface IAdminService
{
    // EventType CRUD
    Task<PagedResult<EventTypeDto>> GetEventTypesAsync(int page = 1, int pageSize = 50);
    Task<EventTypeDto?> GetEventTypeByIdAsync(Guid id);
    Task<EventTypeDto> CreateEventTypeAsync(CreateEventTypeRequest request);
    Task<EventTypeDto?> UpdateEventTypeAsync(Guid id, UpdateEventTypeRequest request);
    Task<bool> DeleteEventTypeAsync(Guid id);

    // Theme CRUD
    Task<PagedResult<ThemeDto>> GetThemesAsync(int page = 1, int pageSize = 50);
    Task<ThemeDto?> GetThemeByIdAsync(Guid id);
    Task<ThemeDto> CreateThemeAsync(CreateThemeRequest request);
    Task<ThemeDto?> UpdateThemeAsync(Guid id, UpdateThemeRequest request);
    Task<bool> DeleteThemeAsync(Guid id);

    // Template CRUD
    Task<PagedResult<TemplateDto>> GetTemplatesAsync(int page = 1, int pageSize = 20, Guid? eventTypeId = null);
    Task<TemplateDto?> GetTemplateByIdAsync(Guid id);
    Task<TemplatePreviewDto?> GetTemplatePreviewAsync(Guid id);
    Task<TemplateDto> CreateTemplateAsync(CreateTemplateRequest request);
    Task<TemplateDto?> UpdateTemplateAsync(Guid id, UpdateTemplateRequest request);
    Task<bool> DeleteTemplateAsync(Guid id);

    // Template Sections
    Task<List<TemplateSectionDto>> GetTemplateSectionsAsync(Guid templateId);
    Task<bool> UpdateTemplateSectionsAsync(Guid templateId, UpdateSectionsRequest request);
}
