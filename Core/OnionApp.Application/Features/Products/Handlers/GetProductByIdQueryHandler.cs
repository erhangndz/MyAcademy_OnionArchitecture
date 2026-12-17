using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnionApp.Application.Base;
using OnionApp.Application.Features.Products.Queries;
using OnionApp.Application.Features.Products.Results;
using OnionApp.Application.Interfaces.PersistenceContracts;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Products.Handlers
{
    public class GetProductByIdQueryHandler(IRepository<Product> _repository,
                                            IMapper _mapper) : IRequestHandler<GetProductByIdQuery, BaseResult<GetProductByIdQueryResult>>
    {
        public async Task<BaseResult<GetProductByIdQueryResult>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetQueryable()
                                           .Include(x => x.Category)
                                           .FirstOrDefaultAsync(x => x.Id == request.Id);

            if(product is null)
            {
                return BaseResult<GetProductByIdQueryResult>.Fail("Ürün bulunamadı");
            }

            var mappedProduct = _mapper.Map<GetProductByIdQueryResult>(product);

            return BaseResult<GetProductByIdQueryResult>.Success(mappedProduct);
        }
    }
}
