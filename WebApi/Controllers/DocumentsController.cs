using System.Security.Claims;
using BusinessLogic.Interfaces;
using BusinessLogic.Models;
using DataAccess.Entities;
using Microsoft.AspNetCore.Mvc;
using WebApi.Attributes;

namespace WebApi.Controllers;
[Route("[controller]")]
[ApiController]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;
    public DocumentsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpGet]
    [RoleAuthorize(nameof(Role.User))]
    public async Task<ActionResult<IEnumerable<DocumentDto>>> GetUserDocuments()
    {
        string? userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return this.BadRequest("User not authorized");
        }

        var documents = await _documentService.GetUserDocumentsAsync(Guid.Parse(userId));
        return this.Ok(documents);
    }

    [HttpGet("{documentId}")]
    [RoleAuthorize(nameof(Role.User))]
    public async Task<ActionResult<DocumentDto>> GetDocumentById(Guid documentId)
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

        var document = await _documentService.GetByIdAsync(documentId);
        if (document.UserId.ToString() != userId)
        {
            return this.Forbid();
        }

        return this.Ok(document);
    }

    [HttpPost]
    [RoleAuthorize(nameof(Role.User))]
    public async Task<ActionResult<DocumentDto>> CreateDocument(DocumentCreateRequest request)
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

        await _documentService.AddAsync(request);
        return this.Created();
    }

    [HttpPut("{documentId}")]
    [RoleAuthorize(nameof(Role.User))]
    public async Task<IActionResult> UpdateDocument(DocumentUpdateRequest request)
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

        await _documentService.UpdateAsync(request);
        return this.Ok();
    }

    [HttpDelete("{documentId}")]
    [RoleAuthorize(nameof(Role.User))]
    public async Task<IActionResult> DeleteDocumentById(Guid documentId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var document = await _documentService.GetByIdAsync(documentId);

        string? userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return this.BadRequest("User not found");
        }

        if (document.UserId.ToString() != userId)
        {
            return this.Forbid();
        }

        await _documentService.DeleteByIdAsync(document.Id);
        return this.NoContent();
    }

    [HttpGet("{documentId}/export")]
    [RoleAuthorize(nameof(Role.User))]
    public async Task<IActionResult> ExportDocument(Guid documentId)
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

        var (content, fileName) = await _documentService.ExportPdfByIdAsync(documentId, Guid.Parse(userId));
        return File(content, "application/pdf", fileName);
    }
}
