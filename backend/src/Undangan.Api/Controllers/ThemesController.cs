using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Undangan.Application.DTOs.Admin;
using Undangan.Application.Interfaces;

namespace Undangan.Api.Controllers;

[ApiController]
[Route("api/admin/themes")]
[Authorize(Policy = "AdminOnly")]
public class ThemesController : ControllerBase
{
    private readonly IAdminService _adminService;

    public ThemesController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _adminService.GetThemesAsync(page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _adminService.GetThemeByIdAsync(id);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateThemeRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = await _adminService.CreateThemeAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateThemeRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = await _adminService.UpdateThemeAsync(id, request);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _adminService.DeleteThemeAsync(id);
        if (!deleted) return BadRequest(new { message = "Cannot delete theme that is used by templates." });
        return NoContent();
    }
}
