using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Undangan.Application.DTOs.Admin;
using Undangan.Application.Interfaces;

namespace Undangan.Api.Controllers;

[ApiController]
[Route("api/admin/templates")]
[Authorize(Policy = "AdminOnly")]
public class TemplatesController : ControllerBase
{
    private readonly IAdminService _adminService;

    public TemplatesController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] Guid? eventTypeId = null)
    {
        var result = await _adminService.GetTemplatesAsync(page, pageSize, eventTypeId);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _adminService.GetTemplateByIdAsync(id);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpGet("{id:guid}/preview")]
    public async Task<IActionResult> GetPreview(Guid id)
    {
        var result = await _adminService.GetTemplatePreviewAsync(id);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTemplateRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = await _adminService.CreateTemplateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTemplateRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = await _adminService.UpdateTemplateAsync(id, request);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _adminService.DeleteTemplateAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    [HttpGet("{id:guid}/sections")]
    public async Task<IActionResult> GetSections(Guid id)
    {
        var sections = await _adminService.GetTemplateSectionsAsync(id);
        return Ok(sections);
    }

    [HttpPut("{id:guid}/sections")]
    public async Task<IActionResult> UpdateSections(Guid id, [FromBody] UpdateSectionsRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var updated = await _adminService.UpdateTemplateSectionsAsync(id, request);
        if (!updated) return NotFound();
        return Ok(new { message = "Sections updated successfully." });
    }
}
