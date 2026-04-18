using AutoMapper;
using BusinessLogic.Models;
using DataAccess.Entities;

namespace BusinessLogic;
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        _ = this.CreateMap<Template, TemplateDto>()
            .ReverseMap();
        _ = this.CreateMap<Document, DocumentDto>()
            .ReverseMap();
        _ = this.CreateMap<User, UserDto>()
            .ReverseMap();
    }
}
