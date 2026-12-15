using OnionApp.Application.Base;
using OnionApp.Application.Features.Categories.Commands;
using OnionApp.Application.Interfaces.PersistenceContracts;
using OnionApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionApp.Application.Features.Categories.Handlers
{
    public class RemoveCategoryCommandHandler(IRepository<Category> _repository,
                                              IUnitOfWork _unitOfWork)
    {

        public async Task<BaseResult<object>> Handle(RemoveCategoryCommand request)
        {
            var category = await _repository.GetByIdAsync(request.Id);
            if(category is null)
            {
                return BaseResult<object>.Fail("Kategori Bulunamadı.");
            }

            _repository.Delete(category);
            var result = await _unitOfWork.SaveChangesAsync();
            if (!result)
            {
                return BaseResult<object>.Fail("Silme işlemi başarısız.");
            }

            return BaseResult<object>.Success();
        }


    }
}
