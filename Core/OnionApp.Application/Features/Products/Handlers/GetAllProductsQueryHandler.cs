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
    public class GetAllProductsQueryHandler(IRepository<Product> _repository,IMapper _mapper) : IRequestHandler<GetAllProductsQuery, BaseResult<List<GetAllProductsQueryResult>>>
    {
        public async Task<BaseResult<List<GetAllProductsQueryResult>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _repository.GetQueryable()
                                            .Include(x => x.Category)
                                            .AsNoTracking()
                                            .ToListAsync();    
            var mappedProducts = _mapper.Map<List<GetAllProductsQueryResult>>(products);
            return BaseResult<List<GetAllProductsQueryResult>>.Success(mappedProducts);
        }
    }
}
