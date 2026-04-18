using DataAccess.Interfaces;
using DataAccess.Repositories;

namespace DataAccess.Data;
public class UnitOfWork(DocGeneratorDbContext context) : IUnitOfWork
{
    private readonly DocGeneratorDbContext context = context;

    public ITemplateRepository TemplateRepository { get; } = new TemplateRepository(context);

    public IDocumentRepository DocumentRepository { get; } = new DocumentRepository(context);

    public IUserRepository UserRepository { get; } = new UserRepository(context);

    public ILogRepository LogRepository { get; } = new LogRepository(context);

    public async Task SaveAsync()
    {
        _ = await this.context.SaveChangesAsync();
    }
}
