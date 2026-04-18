using BusinessLogic.Models;

namespace BusinessLogic.Interfaces;
public interface ITemplateService : ICrud<TemplateDto>
{
    Task AddAsync(TemplateCreateRequest model);

    Task UpdateAsync(TemplateUpdateRequest model);
}
