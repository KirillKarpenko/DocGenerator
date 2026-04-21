using System.Security.Claims;
using BusinessLogic.Interfaces;
using BusinessLogic.Models;
using DataAccess.Entities;
using Microsoft.AspNetCore.Mvc;
using WebApi.Attributes;

namespace WebApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class TemplatesController : ControllerBase
{
    private readonly ITemplateService templateService;
    public TemplatesController(ITemplateService templateService)
    {
        this.templateService = templateService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TemplateDto>>> GetTemplates()
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var templates = await this.templateService.GetAllAsync();
        return this.Ok(templates);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TemplateDto>> GetTemplate(Guid id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var template = await this.templateService.GetByIdAsync(id);
        return this.Ok(template);
    }

    [HttpPost]
    [RoleAuthorize(nameof(Role.Admin))]
    public async Task<ActionResult<TemplateDto>> CreateTemplate(TemplateCreateRequest request)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        string? userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return this.BadRequest("User not authorized");
        }

        await this.templateService.AddAsync(request);
        return this.Created();
    }

    [HttpPut("{templateId}")]
    [RoleAuthorize(nameof(Role.Admin))]
    public async Task<IActionResult> UpdateTemplate(TemplateUpdateRequest request)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        string? userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return this.BadRequest("User not authorized");
        }

        await this.templateService.UpdateAsync(request);
        return this.Ok();
    }

    [HttpDelete("{templateId}")]
    [RoleAuthorize(nameof(Role.Admin))]
    public async Task<IActionResult> DeleteTemplateById(Guid templateId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var template = await this.templateService.GetByIdAsync(templateId);

        await this.templateService.DeleteAsync(template);
        return this.NoContent();
    }
}
