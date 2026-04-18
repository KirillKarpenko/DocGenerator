namespace DataAccess.Interfaces;
public interface IUnitOfWork
{
    ITemplateRepository TemplateRepository { get; }

    IDocumentRepository DocumentRepository { get; }

    IUserRepository UserRepository { get; }

    ILogRepository LogRepository { get; }

    Task SaveAsync();
}
