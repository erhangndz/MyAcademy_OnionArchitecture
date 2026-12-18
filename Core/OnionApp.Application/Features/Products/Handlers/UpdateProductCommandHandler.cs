using AutoMapper;
using FluentValidation;
using MediatR;
using OnionApp.Application.Base;
using OnionApp.Application.Features.Products.Commands;
using OnionApp.Application.Interfaces.PersistenceContracts;
using OnionApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionApp.Application.Features.Products.Handlers
{
    public class UpdateProductCommandHandler(IRepository<Product> _repository,
                                             IUnitOfWork _unitOfWork,
                                             IMapper _mapper,
                                             IValidator<Product> _validator) : IRequestHandler<UpdateProductCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id);
            if(product is null)
            {
                return BaseResult<object>.Fail("Ürün bulunamadı");
            }

           _mapper.Map(request, product);

            var validationResult = await _validator.ValidateAsync(product);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            _repository.Update(product);
            var result = await _unitOfWork.SaveChangesAsync();
            if (!result)
            {
                return BaseResult<object>.Fail("Güncelleme başarısız.");
            }

            return BaseResult<object>.Success();
        }
    }
}
