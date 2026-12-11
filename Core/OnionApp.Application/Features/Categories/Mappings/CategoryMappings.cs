using AutoMapper;
using OnionApp.Application.Features.Categories.Commands;
using OnionApp.Application.Features.Categories.Results;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Categories.Mappings
{
    public class CategoryMappings: Profile
    {
        public CategoryMappings()
        {
            CreateMap<Category,GetAllCategoriesQueryResult>();
            CreateMap<CreateCategoryCommand,Category>();
        }
    }
}
