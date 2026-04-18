using System.Linq.Expressions;
using DataAccess.Data;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;
public class TemplateRepository : ITemplateRepository
{
    private readonly DbSet<Template> dbSet;
    private readonly DocGeneratorDbContext context;

    public TemplateRepository(DocGeneratorDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this.dbSet = context.Set<Template>();
        this.context = context;
    }

    public async Task<IEnumerable<Template>> GetFilteredAsync(Expression<Func<Template, bool>> filter)
    {
        return await this.dbSet
            .Include(e => e.Documents)
            .Where(filter)
            .ToListAsync();
    }

    public async Task<Template?> GetByIdAsync(Guid id)
    {
        return await this.dbSet
            .Where(e => e.Id == id)
            .Include(e => e.Documents)
            .SingleOrDefaultAsync();
    }

    public async Task AddAsync(Template entity)
    {
        entity.Id = Guid.NewGuid();
        _ = await this.dbSet.AddAsync(entity);
        _ = await this.context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Template entity)
    {
        var local = this.context.Templates.Local.FirstOrDefault(entry => entry.Id == entity.Id);

        if (local != null)
        {
            this.context.Entry(local).State = EntityState.Detached;
        }

        this.context.Entry(entity).State = EntityState.Modified;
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

    public async Task UpdateAsync(Template entity)
    {
        var local = this.context.Templates.Local.FirstOrDefault(entry => entry.Id == entity.Id);

        if (local != null)
        {
            this.context.Entry(local).State = EntityState.Detached;
        }

        _ = this.context.Templates.Attach(entity);
        this.context.Entry(entity).State = EntityState.Modified;

        _ = await this.context.SaveChangesAsync();
    }
}
