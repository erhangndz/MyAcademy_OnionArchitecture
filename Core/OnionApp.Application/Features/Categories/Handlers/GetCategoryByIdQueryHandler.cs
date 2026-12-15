using AutoMapper;
using OnionApp.Application.Base;
using OnionApp.Application.Features.Categories.Queries;
using OnionApp.Application.Features.Categories.Results;
using OnionApp.Application.Interfaces.PersistenceContracts;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Categories.Handlers
{
    public class GetCategoryByIdQueryHandler(IRepository<Category> _repository, IMapper _mapper)
    {


        public async Task<BaseResult<GetCategoryByIdQueryResult>> Handle(GetCategoryByIdQuery request)
        {
            var category = await _repository.GetByIdAsync(request.Id);

            if(category is null)
            {
               return BaseResult<GetCategoryByIdQueryResult>.Fail("Kategori Bulunamadı");
            }

            var mappedCategory = _mapper.Map<GetCategoryByIdQueryResult>(category);

            return BaseResult<GetCategoryByIdQueryResult>.Success(mappedCategory);
        }


    }
}
