using AutoMapper;
using FluentValidation;
using MediatR;
using OnionApp.Application.Base;
using OnionApp.Application.Features.Products.Commands;
using OnionApp.Application.Interfaces.PersistenceContracts;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Products.Handlers
{
    public class CreateProductCommandHandler(IRepository<Product> _repository,
                                             IUnitOfWork _unitOfWork,
                                             IMapper _mapper,
                                             IValidator<Product> _validator) : IRequestHandler<CreateProductCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = _mapper.Map<Product>(request);
            var validationResult = await _validator.ValidateAsync(product);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            await _repository.CreateAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return BaseResult<object>.Success();
        }
    }
}
