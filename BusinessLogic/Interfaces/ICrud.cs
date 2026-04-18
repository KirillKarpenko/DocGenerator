namespace BusinessLogic.Interfaces;
public interface ICrud<TModel>
    where TModel : class
{
    Task<IEnumerable<TModel>> GetAllAsync();

    Task<TModel> GetByIdAsync(Guid id);

    Task DeleteAsync(TModel model);

    Task DeleteByIdAsync(Guid modelId);
}
