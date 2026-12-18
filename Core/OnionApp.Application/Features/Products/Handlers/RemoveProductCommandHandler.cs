using MediatR;
using OnionApp.Application.Base;
using OnionApp.Application.Features.Products.Commands;
using OnionApp.Application.Interfaces.PersistenceContracts;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Products.Handlers
{
    public class RemoveProductCommandHandler(IRepository<Product> _repository,
                                             IUnitOfWork _unitOfWork) : IRequestHandler<RemoveProductCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(RemoveProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id);
            if(product is null)
            {
                return BaseResult<object>.Fail("Ürün bulunamadı");
            }

            _repository.Delete(product);

            var result = await _unitOfWork.SaveChangesAsync();

            if (!result)
            {
                return BaseResult<object>.Fail("Silme işlemi başarısız.");
            }

            return BaseResult<object>.Success();
        }
    }
}
