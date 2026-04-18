using System.Linq.Expressions;

namespace DataAccess.Interfaces;
public interface IRepository<TEntity>
{
    Task<IEnumerable<TEntity>> GetFilteredAsync(Expression<Func<TEntity, bool>> filter);

    Task<TEntity?> GetByIdAsync(Guid id);

    Task AddAsync(TEntity entity);

    Task DeleteAsync(TEntity entity);

    Task DeleteByIdAsync(Guid id);

    Task UpdateAsync(TEntity entity);
}
