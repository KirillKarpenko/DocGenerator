using System.Linq.Expressions;
using DataAccess.Data;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;
public class LogRepository : ILogRepository
{
    private readonly DbSet<Log> dbSet;
    private readonly DocGeneratorDbContext context;

    public LogRepository(DocGeneratorDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this.dbSet = context.Set<Log>();
        this.context = context;
    }

    public async Task<IEnumerable<Log>> GetFilteredAsync(Expression<Func<Log, bool>> filter)
    {
        return await this.dbSet
            .Include(e => e.User)
            .Where(filter)
            .ToListAsync();
    }

    public async Task<Log?> GetByIdAsync(Guid id)
    {
        return await this.dbSet
            .Include(e => e.User)
            .Where(e => e.Id == id)
            .SingleOrDefaultAsync();
    }

    public async Task AddAsync(Log entity)
    {
        entity.Id = Guid.NewGuid();
        _ = await this.dbSet.AddAsync(entity);
        _ = await this.context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Log entity)
    {
        var local = this.context.Logs.Local.FirstOrDefault(entry => entry.Id == entity.Id);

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

    public async Task UpdateAsync(Log entity)
    {
        var local = this.context.Logs.Local.FirstOrDefault(entry => entry.Id == entity.Id);

        if (local != null)
        {
            this.context.Entry(local).State = EntityState.Detached;
        }

        _ = this.context.Logs.Attach(entity);
        this.context.Entry(entity).State = EntityState.Modified;

        _ = await this.context.SaveChangesAsync();
    }
}
