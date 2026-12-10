using AutoMapper;
using OnionApp.Application.Base;
using OnionApp.Application.Features.Categories.Results;
using OnionApp.Application.Interfaces.PersistenceContracts;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Categories.Handlers
{
    public class GetAllCategoriesQueryHandler(IRepository<Category> _repository, IMapper _mapper)
    {

        public async Task<BaseResult<List<GetAllCategoriesQueryResult>>> Handle()
        {
            var categories = await _repository.GetAllAsync();
            var mappedCategories = _mapper.Map<List<GetAllCategoriesQueryResult>>(categories);
            return BaseResult<List<GetAllCategoriesQueryResult>>.Success(mappedCategories);
        }

    }
}
