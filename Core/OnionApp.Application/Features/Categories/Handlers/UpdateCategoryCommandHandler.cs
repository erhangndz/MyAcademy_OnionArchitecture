using AutoMapper;
using FluentValidation;
using OnionApp.Application.Base;
using OnionApp.Application.Features.Categories.Commands;
using OnionApp.Application.Interfaces.PersistenceContracts;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Categories.Handlers
{
    public class UpdateCategoryCommandHandler(IRepository<Category> _repository,
                                              IUnitOfWork _unitOfWork,
                                              IMapper _mapper,
                                              IValidator<Category> _validator)
    {

        public async Task<BaseResult<object>> Handle(UpdateCategoryCommand request)
        {
            var category = await _repository.GetByIdAsync(request.Id);

            if(category is null)
            {
                return BaseResult<object>.Fail("Kategori Bulunamadı");
            }

            category = _mapper.Map(request,category);

            var validationResult = await _validator.ValidateAsync(category);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            _repository.Update(category);
            var result = await _unitOfWork.SaveChangesAsync();
            if (!result)
            {
                return BaseResult<object>.Fail("Güncelleme başarısız.");
            }

            return BaseResult<object>.Success();
        }

    }
}
