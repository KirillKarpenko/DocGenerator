using System.Text;
using System.Text.Json;
using AutoMapper;
using BusinessLogic.Interfaces;
using BusinessLogic.Models;
using BusinessLogic.Validation;
using DataAccess.Interfaces;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;

using Document = DataAccess.Entities.Document;

namespace BusinessLogic.Services;
public class DocumentService(IUnitOfWork uow, IMapper mapper) : IDocumentService
{
    private readonly IUnitOfWork _uow = uow;

    private readonly IMapper _mapper = mapper;

    public async Task<IEnumerable<DocumentDto>> GetAllAsync()
    {
        var documents = await _uow.DocumentRepository.GetFilteredAsync(f => true);
        if (documents is null)
        {
            throw new NotFoundException();
        }

        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    public async Task<IEnumerable<DocumentDto>> GetUserDocumentsAsync(Guid userId)
    {
        var documents = await _uow.DocumentRepository.GetFilteredAsync(f => f.UserId == userId);
        if (documents is null)
        {
            throw new NotFoundException();
        }

        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    public async Task<DocumentDto> GetByIdAsync(Guid id)
    {
        var document = await _uow.DocumentRepository.GetByIdAsync(id);
        if (document is null)
        {
            throw new NotFoundException();
        }

        var documentDto = _mapper.Map<DocumentDto>(document);

        var template = await _uow.TemplateRepository.GetByIdAsync(document.TemplateId) ?? throw new NotFoundException();

        documentDto.TemplateContent = template.Content;

        return documentDto;
    }

    public async Task AddAsync(DocumentCreateRequest model)
    {
        if (model is null)
        {
            throw new ServiceException("Model is null");
        }

        var template = await _uow.TemplateRepository.GetByIdAsync(model.TemplateId) ?? throw new NotFoundException();

        var document = new Document
        {
            Id = Guid.NewGuid(),
            UserId = model.UserId,
            TemplateId = model.TemplateId,
            Name = model.Name,
            DataJson = model.DataJson,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        await _uow.DocumentRepository.AddAsync(document);
        await _uow.SaveAsync();
    }

    public async Task UpdateAsync(DocumentUpdateRequest model)
    {
        if (model is null)
        {
            throw new ServiceException("Model is null");
        }

        var document = await _uow.DocumentRepository.GetByIdAsync(model.Id);
        if (document is null)
        {
            throw new NotFoundException();
        }

        if (document.UserId != model.UserId)
        {
            throw new UnauthorizedException("User not authorized to update this document");
        }

        document.DataJson = model.DataJson;
        document.UpdatedAt = DateTime.Now;

        await _uow.DocumentRepository.UpdateAsync(document);
        await _uow.SaveAsync();
    }

    public async Task DeleteAsync(DocumentDto model)
    {
        await _uow.DocumentRepository.DeleteAsync(_mapper.Map<Document>(model));
        await _uow.SaveAsync();
    }

    public async Task DeleteByIdAsync(Guid modelId)
    {
        await _uow.DocumentRepository.DeleteByIdAsync(modelId);
        await _uow.SaveAsync();
    }

    public async Task<IEnumerable<DocumentDto>> GetByTemplateIdAsync(Guid templateId)
    {
        var allDocuments = await _uow.DocumentRepository.GetFilteredAsync(f => true);
        if (allDocuments is null)
        {
            throw new NotFoundException();
        }

        var selectedDocuments = allDocuments
            .Where(r => r.TemplateId == templateId);
        return _mapper.Map<IEnumerable<DocumentDto>>(selectedDocuments);
    }

    public async Task<(byte[] Content, string FileName)> ExportPdfByIdAsync(Guid documentId, Guid requestingUserId)
    {
        var document = await _uow.DocumentRepository.GetByIdAsync(documentId)
            ?? throw new NotFoundException();

        if (document.UserId != requestingUserId)
        {
            throw new UnauthorizedException("User not authorized to export this document");
        }

        var template = await _uow.TemplateRepository.GetByIdAsync(document.TemplateId)
            ?? throw new NotFoundException();

        // Deserialize the stored JSON data into a key-value dictionary
        Dictionary<string, string> data;
        try
        {
            data = JsonSerializer.Deserialize<Dictionary<string, string>>(document.DataJson ?? "{}")
                   ?? new Dictionary<string, string>();
        }
        catch (JsonException)
        {
            data = new Dictionary<string, string> { { "Data", document.DataJson ?? string.Empty } };
        }

        // Fill in the template placeholders
        var filledContent = template.Content ?? string.Empty;
        foreach (var (key, value) in data)
        {
            filledContent = filledContent.Replace($"<{key}>", value);
        }

        using var ms = new MemoryStream();

        var pdfWriter = new PdfWriter(ms);
        pdfWriter.SetCloseStream(false); // prevent PdfWriter from closing the MemoryStream

        using var pdf = new PdfDocument(pdfWriter);
        using var layout = new iText.Layout.Document(pdf, PageSize.A4);

        var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
        var normalFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

        layout.Add(new Paragraph(document.Name)
            .SetFont(boldFont)
            .SetFontSize(20)
            .SetTextAlignment(TextAlignment.CENTER)
            .SetMarginBottom(20));

        layout.Add(new Paragraph(filledContent)
            .SetFont(normalFont)
            .SetFontSize(12)
            .SetMarginBottom(30));

        layout.Add(new Paragraph($"Exported on {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC")
            .SetFont(normalFont)
            .SetFontSize(8)
            .SetFontColor(iText.Kernel.Colors.ColorConstants.GRAY)
            .SetTextAlignment(TextAlignment.RIGHT));

        layout.Close();

        var safeFileName = string.Concat(document.Name.Split(System.IO.Path.GetInvalidFileNameChars()));
        return (ms.ToArray(), $"{safeFileName}.pdf");
    }
}
