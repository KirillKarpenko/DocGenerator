using System.Linq.Expressions;
using DataAccess.Data;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;
public class UserRepository : IUserRepository
{
    private readonly DbSet<User> dbSet;
    private readonly DocGeneratorDbContext context;

    public UserRepository(DocGeneratorDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this.dbSet = context.Set<User>();
        this.context = context;
    }

    public async Task<IEnumerable<User>> GetFilteredAsync(Expression<Func<User, bool>> filter)
    {
        return await this.dbSet
            .Include(e => e.Documents)
            .Include(e => e.Logs)
            .Where(filter)
            .ToListAsync();
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await this.dbSet
            .Include(e => e.Documents)
            .Include(e => e.Logs)
            .Where(e => e.Id == id)
            .SingleOrDefaultAsync();
    }

    public async Task<User?> GetByNameAsync(string name)
    {
        return await this.dbSet
            .Include(e => e.Documents)
            .Include(e => e.Logs)
            .Where(e => e.Username == name)
            .SingleOrDefaultAsync();
    }

    public async Task AddAsync(User entity)
    {
        entity.Id = Guid.NewGuid();
        _ = await this.dbSet.AddAsync(entity);
        _ = await this.context.SaveChangesAsync();
    }

    public async Task DeleteAsync(User entity)
    {
        var local = this.context.Users.Local.FirstOrDefault(entry => entry.Id == entity.Id);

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

    public async Task UpdateAsync(User entity)
    {
        var local = this.context.Users.Local.FirstOrDefault(entry => entry.Id == entity.Id);

        if (local != null)
        {
            this.context.Entry(local).State = EntityState.Detached;
        }

        _ = this.context.Users.Attach(entity);
        this.context.Entry(entity).State = EntityState.Modified;

        _ = await this.context.SaveChangesAsync();
    }
}
