using BusinessLogic.Models;

namespace BusinessLogic.Interfaces;
public interface IDocumentService : ICrud<DocumentDto>
{
    Task<IEnumerable<DocumentDto>> GetUserDocumentsAsync(Guid userId);

    Task AddAsync(DocumentCreateRequest model);

    Task UpdateAsync(DocumentUpdateRequest model);

    Task<(byte[] Content, string FileName)> ExportPdfByIdAsync(Guid documentId, Guid requestingUserId);
}
