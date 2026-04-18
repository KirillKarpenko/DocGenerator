using System.Linq.Expressions;
using DataAccess.Data;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;
public class DocumentRepository : IDocumentRepository
{
    private readonly DbSet<Document> dbSet;
    private readonly DocGeneratorDbContext context;

    public DocumentRepository(DocGeneratorDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this.dbSet = context.Set<Document>();
        this.context = context;
    }

    public async Task<IEnumerable<Document>> GetFilteredAsync(Expression<Func<Document, bool>> filter)
    {
        return await this.dbSet
            .Include(e => e.User)
            .Include(e => e.Template)
            .Where(filter)
            .ToListAsync();
    }

    public async Task<Document?> GetByIdAsync(Guid id)
    {
        return await this.dbSet
            .Include(e => e.User)
            .Include(e => e.Template)
            .Where(e => e.Id == id)
            .SingleOrDefaultAsync();
    }

    public async Task AddAsync(Document entity)
    {
        entity.Id = Guid.NewGuid();
        _ = await this.dbSet.AddAsync(entity);
        _ = await this.context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Document entity)
    {
        var local = this.context.Documents.Local.FirstOrDefault(entry => entry.Id == entity.Id);

        if (local != null)
        {
            this.context.Entry(local).State = EntityState.Detached;
        }

        _ = this.dbSet.Remove(entity);
        _ = await this.context.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        var entity = await this.dbSet.FindAsync(id);
        if (entity != null)
        {
            this.context.Entry(entity).State = EntityState.Detached;
            _ = this.dbSet.Remove(entity);
            _ = await this.context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Document entity)
    {
        var local = this.context.Documents.Local.FirstOrDefault(entry => entry.Id == entity.Id);

        if (local != null)
        {
            this.context.Entry(local).State = EntityState.Detached;
        }

        _ = this.context.Documents.Attach(entity);
        this.context.Entry(entity).State = EntityState.Modified;

        _ = await this.context.SaveChangesAsync();
    }
}
