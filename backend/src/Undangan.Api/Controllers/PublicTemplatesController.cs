using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Undangan.Application.Interfaces;

namespace Undangan.Api.Controllers;

[ApiController]
[Route("api/templates")]
public class PublicTemplatesController : ControllerBase
{
    private readonly IAppDbContext _db;

    public PublicTemplatesController(IAppDbContext db)
    {
        _db = db;
    }

    // GET /api/templates - List active templates for users
    [HttpGet]
    public async Task<IActionResult> ListTemplates([FromQuery] string? eventType = null)
    {
        var query = _db.Templates
            .Where(t => t.IsActive)
            .Include(t => t.EventType)
            .Include(t => t.Theme)
            .Include(t => t.Sections)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(eventType))
        {
            query = query.Where(t => t.EventType.Slug == eventType.ToLower());
        }

        var templates = await query
            .OrderBy(t => t.EventType.Name)
            .ThenBy(t => t.Name)
            .Select(t => new
            {
                id = t.Id,
                name = t.Name,
                description = t.Description,
                eventTypeId = t.EventTypeId,
                eventTypeName = t.EventType.Name,
                eventTypeSlug = t.EventType.Slug,
                themeName = t.Theme.Name,
                previewImage = t.PreviewImage,
                pricingType = t.PricingType,
                sectionCount = t.Sections.Count,
                createdAt = t.CreatedAt
            })
            .ToListAsync();

        return Ok(new { success = true, data = templates });
    }

    // GET /api/templates/{id} - Get template details
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTemplate(Guid id)
    {
        var template = await _db.Templates
            .Include(t => t.EventType)
            .Include(t => t.Theme)
            .Include(t => t.Sections.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(t => t.Id == id && t.IsActive);

        if (template == null)
            return NotFound(new { success = false, message = "Template not found" });

        return Ok(new
        {
            success = true,
            data = new
            {
                id = template.Id,
                name = template.Name,
                description = template.Description,
                eventTypeId = template.EventTypeId,
                eventTypeName = template.EventType.Name,
                eventTypeSlug = template.EventType.Slug,
                themeName = template.Theme.Name,
                previewImage = template.PreviewImage,
                pricingType = template.PricingType,
                sections = template.Sections.Select(s => new
                {
                    id = s.Id,
                    sectionType = s.SectionType.ToString(),
                    order = s.Order,
                    isEnabled = s.IsEnabled
                }),
                createdAt = template.CreatedAt
            }
        });
    }
}
