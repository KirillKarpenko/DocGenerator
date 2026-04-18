using AutoMapper;
using BusinessLogic.Interfaces;
using BusinessLogic.Models;
using BusinessLogic.Validation;
using DataAccess.Entities;
using DataAccess.Interfaces;

namespace BusinessLogic.Services;
public class TemplateService(IUnitOfWork uow, IMapper mapper) : ITemplateService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IMapper _mapper = mapper;

    public async Task<IEnumerable<TemplateDto>> GetAllAsync()
    {
        var templates = await _uow.TemplateRepository.GetFilteredAsync(f => true);
        if (templates is null)
        {
            throw new NotFoundException();
        }

        return _mapper.Map<IEnumerable<TemplateDto>>(templates);
    }

    public async Task<TemplateDto> GetByIdAsync(Guid id)
    {
        var template = await _uow.TemplateRepository.GetByIdAsync(id);
        if (template is null)
        {
            throw new NotFoundException();
        }

        return _mapper.Map<TemplateDto>(template);
    }

    public async Task AddAsync(TemplateCreateRequest model)
    {
        if (model is null)
        {
            throw new ServiceException("Model is null");
        }

        var template = new Template
        {
            Id = Guid.NewGuid(),
            Title = model.Title,
            Description = model.Description,
            Content = model.Content,
            FieldsJson = model.FieldsJson,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };

        await _uow.TemplateRepository.AddAsync(template);
        await _uow.SaveAsync();
    }

    public async Task UpdateAsync(TemplateUpdateRequest model)
    {
        if (model is null)
        {
            throw new ServiceException("Model is null");
        }

        var template = await _uow.TemplateRepository.GetByIdAsync(model.Id);
        if (template is null)
        {
            throw new NotFoundException();
        }

        template.Title = model.Title;
        template.Description = model.Description;
        template.Content = model.Content;
        template.FieldsJson = model.FieldsJson;
        template.UpdatedAt = DateTime.Now;

        await _uow.TemplateRepository.UpdateAsync(template);
        await _uow.SaveAsync();
    }

    public async Task DeleteAsync(TemplateDto model)
    {
        await _uow.TemplateRepository.DeleteAsync(_mapper.Map<Template>(model));
        await _uow.SaveAsync();
    }

    public async Task DeleteByIdAsync(Guid modelId)
    {
        var model = await _uow.TemplateRepository.GetByIdAsync(modelId);
        if (model is null)
        {
            throw new NotFoundException("Template could not be found");
        }

        await _uow.TemplateRepository.DeleteByIdAsync(modelId);
        await _uow.SaveAsync();
    }
}
