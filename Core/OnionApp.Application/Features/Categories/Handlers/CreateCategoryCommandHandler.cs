using AutoMapper;
using FluentValidation;
using OnionApp.Application.Base;
using OnionApp.Application.Features.Categories.Commands;
using OnionApp.Application.Interfaces.PersistenceContracts;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Categories.Handlers
{
    public class CreateCategoryCommandHandler(IRepository<Category> _repository,
                                              IMapper _mapper,
                                              IValidator<Category> _validator,
                                              IUnitOfWork _unitOfWork)
    {

        public async Task<BaseResult<object>> Handle(CreateCategoryCommand request)
        {
            var category = _mapper.Map<Category>(request);
            var validationResult = await _validator.ValidateAsync(category);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            await _repository.CreateAsync(category);
            var result = await _unitOfWork.SaveChangesAsync();
            if (!result)
            {
                return BaseResult<object>.Fail("Ekleme başarısız oldu.");
            }

            return BaseResult<object>.Success(category);
        }

    }
}
